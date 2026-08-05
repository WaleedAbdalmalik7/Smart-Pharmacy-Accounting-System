# pharmacy_backend/services/forecast/prophet_service.py
from prophet import Prophet
import pandas as pd
from utils.forecast_utils import format_prophet_forecast
# التنبؤ بمبيعات الادوية  
class ProphetForecastEngine:
    """
   الكلاس المسئول عن التنبؤ باستخدام خوارزمية بورهوت
    """
    def __init__(self):
        pass

    def create_forecast(self, df, days: int):
        """يقوم بتدريب النموذج وإرجاع النتيجة"""
        if df.empty or len(df) < 5:
            return {"error": "بيانات غير كافية للتدريب"}

        df["ds"] = pd.to_datetime(df["ds"])
        df["y"] = df["y"].astype(float)

  
        model = Prophet(weekly_seasonality=True, yearly_seasonality=True)
        try:
            model.add_country_holidays(country_name='Yemen')
        except:
            pass
        
        model.fit(df)
# ينشئ جدولًا يحتوي على تواريخ الأيام القادمة التي نريد التنبؤ بها، ثم يستخدم النموذج للتنبؤ بالقيم المستقبلية لهذه الأيام.
        future = model.make_future_dataframe(periods=days)
        forecast = model.predict(future)

       
        result_list = format_prophet_forecast(forecast, days)
        return {"forecast": result_list}