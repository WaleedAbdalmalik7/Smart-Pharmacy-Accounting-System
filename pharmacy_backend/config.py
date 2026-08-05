# pharmacy_backend/config.py
import os
from dotenv import load_dotenv

# تحميل .env هذي اللي تحتوي على اسم قاعدة البيانات والسيرفر
load_dotenv()

DB_SERVER = os.getenv("DB_SERVER")
DB_NAME = os.getenv("DB_NAME")
DB_USER = os.getenv("DB_USER")
DB_PASSWORD = os.getenv("DB_PASSWORD")
DB_DRIVER = os.getenv("DB_DRIVER")

# إعدادات التخزين المؤقت
CACHE_EXPIRY_MINUTES = 60

# مستوى الثقة للتنبؤات لنموذج prophet
PROPHET_INTERVAL_WIDTH = 0.85
#هنا مدى سرعة استجابة النموذج للتغيرات المفاجئ ة  وومدى مرونة النموذح لتغيير الاتجاه
# تقليل هذا الرقم يجعل النموذج أكثر حساسية للتغيرات المفاجئة في البيانات، بينما زيادة هذا الرقم يجعل النموذج أقل حساسية وأكثر استقرارًا. القيمة الافتراضية هي 0.05، ويمكن تعديلها حسب طبيعة البيانات ومتطلبات التنبؤ.
PROPHET_CHANGEPOINT_PRIOR_SCALE = 0.05

# تنظيف مخرجات البرنامج  من الرسائل غير الضرورية
import logging
logging.getLogger("cmdstanpy").setLevel(logging.ERROR)
logging.getLogger("prophet").setLevel(logging.ERROR)
logging.getLogger("stan").setLevel(logging.ERROR)


# يهيئ البيئة

# يضبط الاتصال بقاعدة البيانات

# يحدد معاملات التنبؤ

# يضبط مستويات التسجيل

# يعزل الإعدادات عن منطق التطبيق