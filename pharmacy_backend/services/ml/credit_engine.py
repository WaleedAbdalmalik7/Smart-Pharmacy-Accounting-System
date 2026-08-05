# pharmacy_backend/services/ml/credit_engine.py
#للتنبؤ بمخاطر العملاء الذين بيسددون او لا يسددون 
import pandas as pd
import numpy as np
from xgboost import XGBClassifier
from sklearn.preprocessing import StandardScaler
from datetime import datetime, timedelta
from repositories.ml_repository import get_credit_training_data
import os
import joblib

class CreditEngine:
    MODEL_MAX_AGE_HOURS = 24 
    MODEL_PATH = os.path.join(os.path.dirname(__file__), "models", "credit_model.pkl")
    
    def __init__(self):
        self.model = None
        self.scaler = None
        self.is_trained = False
        self.load_model()

    def load_model(self):
        if os.path.exists(self.MODEL_PATH):
            try:
                data = joblib.load(self.MODEL_PATH)
                saved_time = data.get('time')
                
                if saved_time and (datetime.now() - saved_time) < timedelta(hours=self.MODEL_MAX_AGE_HOURS):
                    self.model = data.get('model')
                    self.scaler = data.get('scaler')
                    self.is_trained = True
                    # print(f"✅ العميل Model Loaded (Age: {int((datetime.now()-saved_time).seconds//3600)}h).")
                    return
            except Exception as e:
                print(f"الخطا في تحميل النموذج وهو{e}")
                try: os.remove(self.MODEL_PATH)
                except: pass

        self.train_model()

    def train_model(self):
        print("تدريب نموذج التنبؤ بان العميل سوف يسدد او لا")
        try:
            df = get_credit_training_data()
            if len(df) > 10:
                feature_cols = ['credit_limit', 'total_sales', 'total_paid', 'invoice_count', 
                               'avg_invoice_age_days', 'sales_volatility', 'max_invoice_value', 
                               'min_invoice_value', 'receipt_count', 'total_receipts']
                
                X = df[feature_cols]
                y = df['is_defaulted']
                # is_defaulted   يجبيب قيمة يا صفر ياواحد اذا كان صفر يعني العميل منضبط
                #واذا كانت واحد يعني العميل متعثر
                count_0 = (y == 0).sum() 
                count_1 = (y == 1).sum() 
                # تم عمل الشرط وذلك من اجل الموازنة في النموذج وجعله لايحفظ بل يفهم
                # من اجل انه النموذج مايتحيزش لانه قد يكون العملاء الذين لايسددون اكثر بكثير من الذي يسددوا وكذا نجعل النموذج انه مايتحيزش 
                if count_1 > 0 and count_0 > 0:
                    scale_pos_weight = count_0 / count_1 
                    # print(f"الرصيد هو = {scale_pos_weight:.3f} (جيد={count_0}, شسيء={count_1})")
                else:
                    scale_pos_weight = 1
                
                self.scaler = StandardScaler()
                x_scaled = self.scaler.fit_transform(X)
                
                self.model = XGBClassifier(
                    n_estimators=100, 
                    max_depth=5,
                    learning_rate=0.1,
                    objective='binary:logistic',
                    eval_metric='auc',
            #       AUC = Area Under ROC Curve
                    # يقيس قدرة النموذج على التمييز بين الفئتين.
                  
                    #هنا من اجل النموذج لايتعصب للفئة الاغلبية الجيدين
                  
                    scale_pos_weight=scale_pos_weight,
                    random_state=42,
                    n_jobs=-1,
                    tree_method='hist'
                )
                self.model.fit(x_scaled, y)
                self.save_model()
                self.is_trained = True
                print("تمت عملية تدريب وحفظ النموذج بنجاح")
        except Exception as e:
            print(f"فشل تدريب نموذج التنبؤ بمخاطر العميل {e}")

    def save_model(self):
        os.makedirs(os.path.dirname(self.MODEL_PATH), exist_ok=True)
        joblib.dump({
            'model': self.model,
            'scaler': self.scaler,
            'time': datetime.now()
        }, self.MODEL_PATH)

    def predict(self, features: dict):
        if not self.is_trained: return 0.5
        try:
            cols = ['credit_limit', 'total_sales', 'total_paid', 'invoice_count', 
                    'avg_invoice_age_days', 'sales_volatility', 'max_invoice_value', 
                    'min_invoice_value', 'receipt_count', 'total_receipts']
            df = pd.DataFrame([features]).reindex(columns=cols, fill_value=0)
            # تتنبا ب الاحتمالات 
            return self.model.predict_proba(self.scaler.transform(df))[0][1]
        except: return 0.5