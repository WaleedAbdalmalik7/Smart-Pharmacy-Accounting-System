# pharmacy_backend/main.py
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from endpoints.forecast_endpoints import router as forecast_router
from endpoints.alert_endpoints import router as alert_router
from endpoints.eda_endpoints import router as eda_router
from endpoints.analytics_endpoints import router as analytics_router
from endpoints.items_endpoints import router as items_router
from endpoints.stockout_endpoints import router as stockout_router
import warnings
import logging

app = FastAPI(title="نظـــام إدارة الصيدلية الذكي", description="API لإدارة التحليلات الذكـــيــة الصيدلية مع ميزات متقدمة مثل التنبؤ بالمبيعات، تنبيهات نفاد المخزون، تحليل البيانات، وغيرها من الخدمات الذكية.", version="1.0.0")
# CORS Middleware لإتاحة الوصول إلى API من أي مصدر (يمكن تخصيصه لاحقًا للسماح فقط لمصادر معينة)
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)
# إخفاء تحذيرات Scikit-Learn المتعلقة بـ Threading
warnings.filterwarnings("ignore", message="`sklearn.utils.parallel.delayed` should be used", category=UserWarning)

# إخفاء تحذيرات المستخدم بشكل عام لتنظيف الشاشة (اختياري)
warnings.filterwarnings("ignore", category=UserWarning)

# إعداد شكل الرسائل ليظهر فقط الأخطاء الحقيقية
logging.basicConfig(level=logging.ERROR)

app.include_router(forecast_router)
app.include_router(alert_router)
app.include_router(eda_router)
app.include_router(analytics_router)
app.include_router(items_router)
app.include_router(stockout_router)
@app.get("/health")
async def health():
    return {"status": "healthy"}

