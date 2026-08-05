# pharmacy_backend/services/advanced_loss_service.py
import numpy as np
import pandas as pd
from services.ml_service import ml_engine
from database import get_expiry_items


#  دالة لتحليل المخاطر المالية والخسارة 
def run_monte_carlo_risk_analysis(months_ahead: int = 6):
    
    try:
        if not ml_engine.is_trained:
            return {"error": "يجب تدريب نماذج الذكاء الاصطناعي أولاً"}
        # هنا ععدد مرات توقع السيناريوهات في كل مرة لحساب نسبة احتمال بيع المخزون 
        NUM_SIMULATIONS = 1000
        
        # تحويل عدد الاشهر التي نتوقعها الى ايام
        df_items = get_expiry_items(days_threshold=30 * months_ahead)
        if df_items.empty:
            return {"message": "لا توجد أدوية مهددة بالخسارة في الفترة القادمة"}

        results = []

        for _, row in df_items.iterrows():
            item_id = int(row['item_id'])
            # كلما قلّت الأيام، زاد خطر الخسارة المالية
            days_left = int(row['days_left'])
            
            price = 0.0
            try:
                price_val = float(row['selling_price'])
            except:
                price_val = 0.0
            
            if price_val <= 0: 
                price_val = 10.0 
            price = price_val
            
            current_stock = float(row['total_quantity'])
        # إذا كان المخزون الحالي صفر أو الأيام المتبقية صفر، فإن الخسارة ستكون كاملة
            if current_stock <= 0 or days_left <= 0:
                continue
            # التنبؤ بطلب الادوية
            avg_demand = ml_engine.predict_demand(item_id)
            #حساب الانحراف المعياري نضربه ب20 بالميه
            std_dev = avg_demand * 0.2
            if std_dev < 0.1: std_dev = 0.1

            demands_sim = np.random.normal(
                loc=avg_demand, 
                scale=std_dev, 
                size=(NUM_SIMULATIONS, days_left)
                )
            demands_sim = np.maximum(demands_sim, 0) 
            # حساب اجمالي المبيعات للسيناريو
            total_sales_sim = demands_sim.sum(axis=1)
            # حساب المخزون المتبقي
            remaining_stock_sim = np.maximum(0, current_stock - total_sales_sim)
            loss_sim = remaining_stock_sim * price
# الخسارة المتوقغعة 
            expected_loss = np.mean(loss_sim)
            # اسواء حالة عند 95 المية
            worst_case_loss = np.percentile(loss_sim, 95)
            # احتمال الخسارة
            probability_of_loss = np.mean(loss_sim > 0)


            if expected_loss > 0: 
                if probability_of_loss > 0: 
                    results.append({
                        "month": pd.to_datetime(row['expiry_date']).strftime('%Y-%m'),
                        "item_name": row['item_name_arabic'],
                        "item_id": item_id,
                        "current_stock": current_stock,
                        "expected_loss": round(expected_loss, 2),
                        "var_95": round(worst_case_loss, 2),
                        "probability": round(probability_of_loss, 2),
                        "days_left": days_left,
                        "risk_level": "Critical" if probability_of_loss > 0.8 else "High" if probability_of_loss > 0.5 else "Low"
                    })
# expected_loss: القيمة بالريال التي نتوقع خسارتها في المتوسط
# var_95 (Value at Risk): أسوأ سيناريو متوقع في 95% من الحالات (إذا كان الوضع سيئاً جداً، كم سأخسر؟).
# probability: احتمالية أن يحدث ذلك (من 0 إلى 1).
# risk_level: تصنيف (Critical, High, Low) بناءً على الاحتمالية.
        if not results:
            return {"message": "المخاطر المالية منخفضة جداً"}

        df_loss = pd.DataFrame(results)
        
        return {
            "summary": {
                "total_expected_loss": round(df_loss['expected_loss'].sum(), 2),
                "total_var_95": round(df_loss['var_95'].sum(), 2),
                "items_at_risk": len(results)
            },
            "details": df_loss.to_dict(orient='records')
            #  orient='records' اجعل كل صف في الجدول عبارة عن كائن مستقل يحتوي على اسم العمود وقيمته
        }

    except Exception as e:
        print(f"Error in Monte Carlo: {e}")
        return {"error": str(e)}