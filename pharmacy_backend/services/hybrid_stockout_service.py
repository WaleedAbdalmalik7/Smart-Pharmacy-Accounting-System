# pharmacy_backend/services/hybrid_stockout_service.py

"""
الملف الهجين الذي يعمل على تدريب نموذجين
 نموذج يتوقع المبيعات ونموذج توصية بالاعتمادعلى المبيعات المستقبلية
"""
import pandas as pd
import numpy as np
from datetime import datetime, timedelta
from prophet import Prophet
from lightgbm import LGBMRegressor

from database import get_current_stock, get_top_items
from repositories.ml_repository import (
    get_training_data_for_stockout,
    get_item_sales_history,
    get_sales_stats_for_dashboard
)

from utils.stockout_utils import (
    prepare_training_features,
    prepare_regressor_input_features,
    determine_stockout_status,
    generate_recommendation
)

from utils.model_persistence import ModelPersistor

import logging

logger = logging.getLogger(__name__)

class HybridStockoutEngine:
    def __init__(self):
        self.prophet_models = {}
        self.lgbm_regressor = None
        self.last_train_time = None
        self.is_training = False 
        
 
        self.persistor = ModelPersistor(filename="stockout_models.pkl")
        self.expiry_hours = 2

        self.load_models()

    def is_model_expired(self):
        """
        دالة تسستدعي دالة التحقق من انتهاء النموذج
        """
        return self.persistor.is_expired(self.last_train_time, self.expiry_hours)

    def load_models(self):
        """تحميل النماذج من القرص"""

        loaded_data = self.persistor.load()
        
        if loaded_data:
            self.lgbm_regressor = loaded_data['lgbm']
            self.prophet_models = loaded_data['prophet']
            self.last_train_time = loaded_data.get('time')
            
            # التحقق من الصلاحية
            if self.is_model_expired():
                print(" ا  إعادة تدريب النموذج لانه انتهت صلاحيتة")
                self.is_trained = False
            else:
                self.is_trained = True
        else:
            self.is_trained = False

    def train_models(self):
        if self.is_training: return False
        self.is_training = True
        print("يبدا تدريب النموذجين الهجين نموذج التنبؤ بالمبيعات ونموذج التوصية  للكمسة المستقبلية")
        
        try:
        
            df_sales = get_training_data_for_stockout()
            df_stock = get_current_stock()
            
            if df_sales.empty:
                print("لا توجد بيانات")
                self.is_training = False
                return False

      
            df = prepare_training_features(df_sales, df_stock)

        
            features_cols = ['current_stock', 'avg_daily_demand', 'sales_volatility', 'transaction_count']
            x = df[features_cols]
            y = df['target_days']

            self.lgbm_regressor = LGBMRegressor(n_estimators=100, learning_rate=0.05, random_state=42, verbose=-1)
            self.lgbm_regressor.fit(x, y)
            print(" تم تدريب نموذج LGBM")

            # استخراج قائمة بارقم عشرة منتجات اكثر مبيعات 
          
            top_items = df.nlargest(100, 'total_sold')['item_id'].tolist() 
            self.prophet_models = {}
            
            for item_id in top_items:
                try:
                    df_item = get_item_sales_history(item_id)
                    # البيانات تكون اكثر من 14 يوم
                    if len(df_item) > 14:
                        # من اجل يتعلم نمط الاسبوع باليوم وليس بالساعات 
                        m = Prophet(daily_seasonality=False, weekly_seasonality=True)
                        m.fit(df_item)
                        self.prophet_models[item_id] = m
                except:
                    continue

            self.last_train_time = datetime.now()
            self.is_training = False
            
            # حفظ النماذج بعد التدريب
            self.persistor.save(self.lgbm_regressor, self.prophet_models)
            
            print(f"تم الانتهاء من التدريب")
            return True

        except Exception as e:
            print(f"وهو خطأ في التدريب: {e}")
            self.is_training = False
            return False
# لتجميع النماذج والمعاذلات في مكان واحد وتسهيل عملية التنبؤ والتوصية
    def predict_dashboard(self, threshold_days: int = 30, risk_filter: str = 'all'):
        if self.lgbm_regressor is None:
            print(" النماذج غير موجودة، جاري التدريب")
            self.train_models()
        """
في حال فشل التدريب بالشرط الاول  فانه يرجع بيانات فارغة ولذلك نجيبله البيانات هذه 
        """
        if self.lgbm_regressor is None:
            return {"kpi": {'critical': 0, 'warning': 0, 'safe': 0}, "nearest_stockout": 0, "data": []}

        df_stock = get_current_stock()
        df_sales_stats = get_sales_stats_for_dashboard()
        
        df_stock['item_id'] = df_stock['item_id'].astype(int)
        df_sales_stats['item_id'] = df_sales_stats['item_id'].astype(int)
        df = pd.merge(df_stock, df_sales_stats, on='item_id', how='left').fillna(0)
        
        if df.empty:
            return {"kpi": {'critical': 0, 'warning': 0, 'safe': 0}, "nearest_stockout": 0, "data": []}

        results = []
        kpi = {'critical': 0, 'warning': 0, 'safe': 0}
        nearest_days = 999

        for _, row in df.iterrows():
            item_id = int(row['item_id'])
            if item_id in self.prophet_models:
                try:
                    #  ينشئ إطار بيانات لأيام الأسبوع القادم.
                    future = self.prophet_models[item_id].make_future_dataframe(periods=7)
                    forecast = self.prophet_models[item_id].predict(future)
                    pred_demand = forecast.tail(7)['yhat'].mean()
                except:
                    pred_demand = row['total_sold'] / 90.0
            else:
                pred_demand = max(0.1, row['total_sold'] / 90.0)

            #  تجهيز الميزات للنموذج
            features_input = prepare_regressor_input_features(row, pred_demand)

            try:
                predicted_days = self.lgbm_regressor.predict(features_input)[0]
            except:
                predicted_days = 999

            days_out = max(0, int(predicted_days))
            
            #  تحديد الحالة والتوصية
            status, color = determine_stockout_status(days_out, threshold_days)
            recommendation = generate_recommendation(status, pred_demand)

            if days_out <= 7: kpi['critical'] += 1
            elif days_out <= threshold_days: kpi['warning'] += 1
            else: kpi['safe'] += 1

            if days_out < nearest_days and row['current_stock'] > 0:
                nearest_days = days_out

            results.append({
                "item_id": item_id,
                "item_name": row['item_name_arabic'],
                "category": "عام",
                "stock": int(row['current_stock']),
                "days_out": days_out,
                "status": status,
                "color": color,
                "recommendation": recommendation
            })
        
        final_results = sorted(results, key=lambda x: x['days_out'])

        if risk_filter != 'all':
            final_results = [r for r in final_results if r['status'] == risk_filter]

        return {
            "kpi": kpi,
            "nearest_stockout": nearest_days if nearest_days != 999 else 0,
            "data": final_results
        }

stockout_engine = HybridStockoutEngine()