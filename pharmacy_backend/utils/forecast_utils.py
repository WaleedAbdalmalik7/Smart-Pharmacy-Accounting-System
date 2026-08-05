# pharmacy_backend/utils/forecast_utils.py
import pandas as pd

def format_prophet_forecast(forecast_df, days: int):
    """
    دالة مساعدة لتنسيق نتائج التنبؤ من Prophet
     DataFrame الناتج من  وتعيد قائمة من القواميس تحتوي على التاريخ
    """
    result = []
    
    for _, row in forecast_df.tail(days).iterrows():
        result.append({
            "date": row['ds'].strftime('%Y-%m-%d'),
            "predicted": round(float(row['yhat']), 2),
            "lower": round(float(row['yhat_lower']), 2),
            "upper": round(float(row['yhat_upper']), 2)
        })
    return result