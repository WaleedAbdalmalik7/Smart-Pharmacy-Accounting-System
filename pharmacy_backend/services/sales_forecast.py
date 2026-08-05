# pharmacy_backend/services/sales_forecast.py
# التنبؤ عن مبيعات الادوية

from database import get_daily_sales

from services.forecast.prophet_service import ProphetForecastEngine

# 
forecast_engine = ProphetForecastEngine()

def forecast_item(item_id: int, days: int = 30):
    """
    الدالة الرئيسية لتنبؤ المبيعات
    """

    df = get_daily_sales(item_id, days=365)
    
   
    return forecast_engine.create_forecast(df, days)