# services/simple_alerts.py
# تنبيهات المخزون المنخفض وانتهاء الصلاحية
import pandas as pd
from database import get_top_items, get_current_stock, get_expiry_items
from services.ml_service import ml_engine

def get_low_stock_alerts(threshold_days: int = 7):
    # بدلاً من فحص 10,000 صنف في المخزون (وهو مكلف جداً)، نركز فقط على الـ 50 صنف الأهم (منتجات "القائمة أ") لأن نفادها هو الذي يسبب أكبر خسارة مالية. هذا يسرع النظام بشكل كبير.
    top_items = get_top_items(limit=50)
    # جلب المخزون الحالي لكل الأصناف في قاعدة البيانات
    all_stock = get_current_stock()
    # 
    stock_map = dict(zip(all_stock['item_id'], all_stock['current_stock']))
    
    alerts = []
    for _, row in top_items.iterrows():
        item_id = int(row['item_id'])
        
        avg_daily = ml_engine.predict_demand(item_id)
        
        current_stock = stock_map.get(item_id, 0) 

        if current_stock <= 0: 
            current_stock = 0.1 
#  (المخزون المتاح) ÷ (المعدل اليومي المتوقع) = عدد الأيام المتبقية.
        days_to_stock_out = current_stock / avg_daily
        
        if days_to_stock_out <= threshold_days:
            alerts.append({
                "item_id": item_id,
                "current_stock": round(current_stock, 2),
                "ai_avg_daily_demand": round(avg_daily, 2),
                "days_to_stock_out": round(days_to_stock_out, 1),
                "is_critical": True
            })
    return alerts

def get_expiry_alerts(days_threshold: int = 30):
    df = get_expiry_items(days_threshold)
    alerts = []
    for _, row in df.iterrows():
        days_left = row['days_left']
        alerts.append({
            "item_id": int(row['item_id']),
            "item_name": row['item_name_arabic'],
            "expiry_date": str(row['expiry_date']),
            "quantity": float(row['total_quantity']),
            "days_left": int(days_left),
            "urgency_level": "حرج" if days_left <= 7 else "تحذير" if days_left <= 30 else "آمن"
        })
    return alerts