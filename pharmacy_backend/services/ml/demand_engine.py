
# pharmacy_backend/services/ml/demand_engine.py
#هذا الملف لعمل التنبؤات بالطلب للادوية
import pandas as pd
import numpy as np

from sklearn.ensemble import RandomForestRegressor
from sklearn.preprocessing import LabelEncoder
from datetime import datetime

from repositories.ml_repository import get_demand_training_data
import os
import joblib

from datetime import timedelta

class DemandEngine:
    MODEL_MAX_AGE_HOURS = 12 
    MODEL_PATH = os.path.join(os.path.dirname(__file__), "models", "demand_model.pkl")
    
    def __init__(self):
        self.model = None
        self.encoder = None
        self.is_trained = False
        self.load_model()

    def load_model(self):
        if os.path.exists(self.MODEL_PATH):
            try:
                data = joblib.load(self.MODEL_PATH)
                saved_time = data.get('time')
                
                if saved_time and (datetime.now() - saved_time) < timedelta(hours=self.MODEL_MAX_AGE_HOURS):
                    self.model = data.get('model')
                    self.encoder = data.get('encoder')
                    self.is_trained = True
                    # print(f"✅ Demand Model Loaded (Age: {int((datetime.now()-saved_time).seconds//3600)}h).")
                    return
            except Exception as e:
                # print(f"⚠️ Demand Load Error: {e}")
                try: os.remove(self.MODEL_PATH)
                except: pass
        
        self.train_model()

    def train_model(self):
        #يبدا تدريب نموذج التنبؤ بالطلب
        try:
            df = get_demand_training_data()
            
            if not df.empty:
                self.encoder = LabelEncoder()
                #تحويل معرف الصنف الى رمز فئوي من اجل التنبؤ او بيحدث تشوه 
                df['item_id_enc'] = self.encoder.fit_transform(df['item_id'])
                
                self.model = RandomForestRegressor(n_estimators=50, random_state=42)
                self.model.fit(df[['item_id_enc', 'day_of_week']], df['quantity'])
                
                self.save_model()
                self.is_trained = True
                print("عملية تدريب النموذج كملت وتم حفظ النموذج بنجاح")
        except Exception as e:
            print(f"حدوث خطا في عملية التدريب ولخطا هو : {e}")

    def save_model(self):
        os.makedirs(os.path.dirname(self.MODEL_PATH), exist_ok=True)
        joblib.dump({
            'model': self.model,
            'encoder': self.encoder,
            'time': datetime.now()
        }, self.MODEL_PATH)

    def predict(self, item_id, target_date=None):
        if not self.is_trained: return 1.0
        try:
            if target_date is None:
                target_date = datetime.now()
            # تحويل تاريخ الهدف إلى يوم الأسبوع (0=الإثنين، 6=الأحد) من أجل التنبؤ
            python_weekday = target_date.weekday() 
            
            enc = self.encoder.transform([item_id])[0]
            #لمنع التنبؤ بقيم اقل او يساوي من صفر
            return max(0.1, self.model.predict([[enc, python_weekday]])[0])
        except: 
            return 1.0