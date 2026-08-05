# pharmacy_backend/services/ml_service.py

from .ml.demand_engine import DemandEngine
from .ml.credit_engine import CreditEngine
import threading
# هنا الطبقة العليا اللي تحتها طبقة تدريب نموذج مخاطر العمكلاء وطلبات الادوية 
class MLEngine:

#    تشغيل النموذجين نموذج التنبؤ بمخاطر العميل والتنبؤ بطلبات الادوية
    def __init__(self):
        self.demand_engine = DemandEngine()
        self.credit_engine = CreditEngine()
        

        self.demand_model = self.demand_engine.model
        self.credit_model = self.credit_engine.model
        self.item_encoder = self.demand_engine.encoder
        self.scaler = self.credit_engine.scaler
        self.is_trained = self.demand_engine.is_trained and self.credit_engine.is_trained

    def predict_demand(self, item_id, target_date=None):
        return self.demand_engine.predict(item_id, target_date)

    def predict_credit_risk(self, customer_features):
        return self.credit_engine.predict(customer_features)

    def train_models(self):

        #  تدريب النموذج حق مخاطر العميل والطلبات الادوية
        errors=[]
        def run_training(engine, engine_name):
            try:
                engine.train_model()
            except Exception as e:
                errors.append(f"{engine_name} خطا التدريب هو  {e}")

        try:
            t1=threading.Thread(target=run_training,args=(self.demand_engine, "DemandEngine"))
            t2=threading.Thread(target=run_training,args=(self.credit_engine, "CreditEngine"))
            t1.start()
            t2.start()
            t1.join()
            t2.join()
            if errors:
                raise Exception(errors[0])
            self.demand_engine.train_model()
            self.credit_engine.train_model()
            
       
            self.demand_model = self.demand_engine.model
            self.credit_model = self.credit_engine.model
            self.item_encoder = self.demand_engine.encoder
            self.scaler = self.credit_engine.scaler
            self.is_trained = self.demand_engine.is_trained and self.credit_engine.is_trained
            
            print("نجاح الاتصال ب API وتدريب النماذج بنجاح")
        except Exception as e:
            print(f"API فشل الاتصال ب {e}")
            self.is_trained = False
            raise
#  دالة تجبر النموذج على اعادة تدريب النموذج اجباري
    def force_retrain(self):
        return self.train_models()


ml_engine = MLEngine()

#  كيف يتعامل بالذاكلاة وبخزن 
# RAM
# │
# ├── ml_engine
# │    ├── demand_engine
# │    │     ├── RandomForest model
# │    │     └── LabelEncoder
# │    │
# │    └── credit_engine
# │          ├── XGBClassifier
# │          └── StandardScaler
