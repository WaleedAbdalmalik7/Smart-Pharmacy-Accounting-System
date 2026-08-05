#هذا الملف مسؤول عن التعامل مع نظام الملفات (إنشاء المجلدات، حفظ الـ Pickle، وتحميله).
# pharmacy_backend/utils/model_persistence.py
import os
import joblib
from datetime import datetime, timedelta

class ModelPersistor:
    """
    كلاس مسؤول عن عمليات حفظ وتحميل النماذج من وإلى القرص الصلب
 
    """
    def __init__(self, filename="trained_models.pkl"):
        
        self.base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
        self.models_dir = os.path.join(self.base_dir, "models")
        self.models_path = os.path.join(self.models_dir, filename)
        
      
        if not os.path.exists(self.models_dir):
            try:
                os.makedirs(self.models_dir)
                print(f" تم إنشاء مجلد النماذج: {self.models_dir}")
            except Exception as e:
                print(f"تعذر إنشاء مجلد النماذج: {e}")

    def is_expired(self, last_train_time, expiry_hours=2):
        """التحقق مما إذا كان النموذج قد انتهت صلاحيته"""
        if last_train_time is None: return False
        elapsed = datetime.now() - last_train_time
        return elapsed.total_seconds() / 3600 > expiry_hours

    def load(self):
        """
        تحميل النماذج من القرص.
        """
        if os.path.exists(self.models_path):
            try:
                print(" جاري تحميل النماذج المحفوظة")
                data = joblib.load(self.models_path)
                print(f" تم تحميل النماذج بنجاح: {data.get('time')})")
                return data
            except Exception as e:
                print(f"خطأ في تحميل النماذج: {e}")
        return None

    def save(self, lgbm_model, prophet_models):
        """حفظ النماذج في ملف."""
        try:
            data = {
                'lgbm': lgbm_model,
                'prophet': prophet_models,
                'time': datetime.now()
            }
            joblib.dump(data, self.models_path)
            print(f" تم حفظ النماذج بنجاح في: {self.models_path}")
        except Exception as e:
            print(f"خطأ في حفظ النماذج: {e}")