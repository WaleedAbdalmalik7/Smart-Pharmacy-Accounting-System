# pharmacy_backend/services/eda_service.py
# التحليل الاستكشافي لافضل يوم في الاسبوع
import pandas as pd
# تفكيك السلسلة الزمنية الى اجزائ اتجاه وموسمية وعشوائية 
from statsmodels.tsa.seasonal import seasonal_decompose

from repositories.sales_repository import get_overall_sales_analysis

def analyze_sales_patterns(days: int = 90):
    try:
        
        df = get_overall_sales_analysis(days)
        
        if df.empty:
            return {"error": "لا توجد بيانات مبيعات للفترة المحددة"}
        # من اجل بايثون تفهم الايام والشهور 
        df['sale_date'] = pd.to_datetime(df['sale_date'])
        df.set_index('sale_date', inplace=True)
        # الايام الفارغة التيلايوجد فيها بيع يملاها بصفوف فارغة فيها اصفار
        df = df.asfreq('D').fillna(0)

        # تجميع البيانات حسب اسم اليوم حساب مجموه ومتوسط المبيعات وتحويلها الى قاموس
        daily_analysis = df.groupby(df.index.day_name())['total_quantity'].agg(['sum', 'mean']).round(2)
        daily_dict = daily_analysis.to_dict('index')
        
        monthly_analysis = df.groupby(df.index.month_name())['total_quantity'].agg(['sum', 'mean']).round(2)
        monthly_dict = monthly_analysis.to_dict('index')

        trend_analysis = {}
    
        if len(df) >= 14: 
            try:
                df_nonzero = df.copy()
                mean_val = df_nonzero['total_quantity'].mean() or 1
                df_nonzero['total_quantity'] = df_nonzero['total_quantity'].replace(0, mean_val)
                # تفكيك السلاسل الزمنية 
                # الاتجاه (Trend): الصعود أو الهبوط طويل المدى (مثل زيادة مبيعات الأنسولين مع تزايد مرضى السكري).
# الموسمية (Seasonality): الأنماط المتكررة دوريًا (مثل زيادة مبيعات الباراسيتامول كل جمعة أو في الشتاء).
# الضجيج (Residual): التقلبات العشوائية غير المتوقعة (مثل بيع 50 علبة أنسولين فجأة بسبب حملة توعية).
                decomposition = seasonal_decompose(df_nonzero['total_quantity'], model='additive', period=7)
            #   حساب الاتجاه الأخير (متوسط المبيعات في الأسبوع الأخير) والاتجاه العام (متوسط المبيعات طوال الفترة)
               
# decomposition.trend: العمود الذي يحتوي على خط الاتجاه العام (المصفوفة التي تم رسمها).
# .tail(7): أخذ آخر 7 نقاط (آخر أسبوع) من خط الاتجاه.
# .mean(): حساب متوسط هذا الأسبوع لمعرفة "أين نحن الآن".

                recent_trend = decomposition.trend.tail(7).mean()
                # حساب الاتجاه العام
                overall_trend = decomposition.trend.mean()
                # هنا نحدد اتجاه الحركة
                trend_analysis = {
                    "recent_trend": round(float(recent_trend), 2) if not pd.isna(recent_trend) else 0,
                    "overall_trend": round(float(overall_trend), 2) if not pd.isna(overall_trend) else 0,
                    "trend_direction": "تصاعدي" if recent_trend > overall_trend else "تنازلي" if recent_trend < overall_trend else "مستقر"
                }
            except Exception as inner_e:
                trend_analysis = {"error": f"تحليل الاتجاه غير متاح: {str(inner_e)}"}
        else:
             trend_analysis = {"error": "البيانات غير كافية لتحليل الاتجاه (أقل من أسبوعين)"}
        
        return {
            "daily_sales": [{"day_name": day, "total_quantity": data["sum"], "avg_quantity": data["mean"]} for day, data in daily_dict.items()],
            "monthly_sales": [{"month_name": month, "total_quantity": data["sum"], "avg_quantity": data["mean"]} for month, data in monthly_dict.items()],
            "trend_analysis": trend_analysis,
            "best_day": max(daily_dict.keys(), key=lambda x: daily_dict[x]["sum"]) if daily_dict else "",
            "worst_day": min(daily_dict.keys(), key=lambda x: daily_dict[x]["sum"]) if daily_dict else ""
        }
    except Exception as e:
        return {"error": f"حدث خطأ أثناء جلب البيانات: {str(e)}"}