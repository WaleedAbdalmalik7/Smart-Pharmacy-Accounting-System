#   الملف لاعداد  الميزات
# pharmacy_backend/utils/stockout_utils.py
import pandas as pd

def prepare_training_features(df_sales, df_stock):
    """
 لاعداد الميزات من البيانات الخامة الي تجي من قاعدة البيانات
    """

    df = pd.merge(df_sales, df_stock, on='item_id', how='inner').fillna(0)

# متوسط الطلب اليومي اجمالي المبيعات على الايام 
    df['avg_daily_demand'] = df['total_sold'] / (df['days_span'] + 1)
    
    # حساب معامل الاختلاف لمعرفة مدى استقرار وتشتت الميبعات  
    df['sales_volatility'] = df['sales_std_dev'] / (df['avg_daily_demand'] + 0.1)
    
    # لحساب الايام المتوقعة 
    df['target_days'] = df['current_stock'] / (df['avg_daily_demand'] + 0.1)
    
    return df
# pred_demand هو الطلب المتوقع من نموذج Prophet
def prepare_regressor_input_features(row, pred_demand: float):
    """
     دالة مساعدة تجهيز مصفوفة الميزات  لنموذج LGBMRegressor.
     لصنف وتجهيز القائمة المطلوبة
    """
    stock = float(row['current_stock'])
    transaction_count = int(row['transaction_count'])
    
   
    volatility = 0
    if row['sales_std_dev'] and pred_demand > 0:
        # لحساب الاختلاف 
        volatility = row['sales_std_dev'] / pred_demand

    features = {
        'current_stock': stock,
        'avg_daily_demand': pred_demand,
        'sales_volatility': volatility,
        'transaction_count': transaction_count
    }
    
    return pd.DataFrame([features])

def determine_stockout_status(days_out: int, threshold_days: int = 30):
    """ 
    هذه من اجل الالوان ننسقها في حال كان بيخلص الصنف او لا
    """
    if days_out <= 7:
        return "حرج", "#F44336"
    elif days_out <= threshold_days:
        return "تحذير", "#FF9800"
    else:
        return "آمن", "#4CAF50"

def generate_recommendation(status: str, pred_demand: float):
    """توليد نص التوصية."""
    if status == "حرج":
        return f"طلب مستعجل  :    {int(pred_demand * 30)}"
    elif status == "تحذير":
        return f"طلب زيادة :   {int(pred_demand * 14)}"
    else:
        return "المخزون كافٍ"