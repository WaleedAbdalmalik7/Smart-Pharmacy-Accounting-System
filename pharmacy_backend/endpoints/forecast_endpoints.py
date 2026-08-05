# pharmacy_backend/endpoints/forecast_endpoints.py

# التنبؤ عن مبيعات الأدوية ونمط الطلب حسب الفئة
from fastapi import APIRouter, Query
from pharmacy_backend.services.forecast.prophet_service import ProphetForecastEngine
from services.sales_forecast import forecast_item
from database import get_category_daily_sales
import pandas as pd
from prophet import Prophet

router = APIRouter(prefix="/forecast", tags=["التنبؤ بمبيعات دواء وفئاتها"])
@router.get("/sales/{item_id}")
async def get_sales_forecast(item_id: int, days: int = Query(30)):
    result = forecast_item(item_id, days)
    return {"data": result}

@router.get("/category-demand/{category_id}")
async def get_category_forecast(category_id: int, days: int = Query(30, ge=7, le=365)):
    # 1. جلب البيانات فقط
    df = get_category_daily_sales(category_id, days=730)
    
    if df.empty or len(df) < 5:
        return {"data": {"error": "بيانات غير كافية"}}

    # 2. تجهيز البيانات
    df["ds"] = pd.to_datetime(df["ds"])
    df["y"] = df["y"].astype(float)
    
    # (إضافة أمان للفرز)
    df = df.sort_values('ds')

    engine = ProphetForecastEngine()
    engine_response = engine.create_forecast(df, days)
    
    if "forecast" in engine_response:
        return {"data": engine_response["forecast"]}
    else:
        # في حال حدوث خطأ داخل المحرك
        return {"data": engine_response}