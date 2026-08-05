#يحتوي على دالة تحليل العملاء وتقييم المخاطر.
# pharmacy_backend/repositories/customer_repository.py
from sqlalchemy import text
import pandas as pd
from connection.db_connection import engine

def get_customer_credit_analysis_ml(ml_engine):
    query = text("""
        SELECT 
            c.customer_id, 
            c.customer_name_ar as customer_name,
            c.credit_limit,
            ISNULL(SUM(CAST(s.total_amount AS FLOAT)), 0) as total_sales,
            ISNULL(SUM(CAST(s.paid_amount AS FLOAT)), 0) as total_paid,
            COUNT(DISTINCT s.sales_invoice_id) as invoice_count,
            AVG(DATEDIFF(DAY, s.invoice_date, GETDATE())) as avg_invoice_age_days,
            ISNULL(STDEV(CAST(s.total_amount AS FLOAT)), 0) as sales_volatility,
            MAX(CAST(s.total_amount AS FLOAT)) as max_invoice_value,
            MIN(CAST(s.total_amount AS FLOAT)) as min_invoice_value,
            ISNULL((SELECT COUNT(*) FROM dbo.receipt_voucher_table rv 
                    WHERE rv.customer_id = c.customer_id), 0) as receipt_count,
            ISNULL((SELECT SUM(CAST(rv.totle AS FLOAT)) 
                    FROM dbo.receipt_voucher_table rv 
                    WHERE rv.customer_id = c.customer_id), 0) as total_receipts,
            ISNULL(SUM(CAST(s.total_amount AS FLOAT)), 0) - 
            ISNULL(SUM(CAST(s.paid_amount AS FLOAT)), 0) as current_debt
        FROM dbo.customer_tabel c
        LEFT JOIN dbo.sales_invoices_table s ON c.customer_id = s.customer_id
            AND s.invoice_date >= DATEADD(YEAR, -2, GETDATE())
        GROUP BY c.customer_id, c.customer_name_ar, c.credit_limit
        HAVING COUNT(s.sales_invoice_id) > 0
    """)
    
    df = pd.read_sql(query, engine)
#   أ. الاستعلام SQL (جلب البيانات)
# هنا يقوم الكود بحساب مؤشرات مالية دقيقة جداً لكل عميل:

# sales_volatility (ذبذبة المبيعات):
# يستخدم STDEV (الانحراف المعياري) على مبالغ الفواتير.
# الهدف: معرفة هل العميل يثبت على مبالغ معينة أم أن مشترياته تتذبذب بشكل جنوني؟ (التذبذب يدل على عدم الاستقرار المالي).
# avg_invoice_age_days (متوسط عمر الفاتورة):
# يحسب متوسط عدد الأيام الماضية منذ تاريخ إصدار الفاتورة.
# الهدف: إذا كان الرقم كبيراً (مثلاً 100 يوم)، فهذا يعني أن العميل توقف عن الشراء مؤخراً (عنصر سلبي). إذا كان صغيراً، فهو عميل نشط.
# receipt_count و total_receipts:
# يجلب عدد الإيصالات المالية ومبلغها (من جدول receipt_voucher_table) لمعرفة مدى التزام العميل بالدفع.
# current_debt (الدين الحالي):
# المعادلة: 
# Debt=Total Sales−Total Paid
# .  
    if df.empty:
        return []

    data = []
    for _, row in df.iterrows():
        total_sales = float(row['total_sales'])
        
        if total_sales <= 0:
            continue
        
        features = {
            'credit_limit': float(row['credit_limit']) if row['credit_limit'] else 0,
            'total_sales': float(row['total_sales']),
            'total_paid': float(row['total_paid']),
            'invoice_count': int(row['invoice_count']),
            'avg_invoice_age_days': float(row['avg_invoice_age_days']) if pd.notna(row['avg_invoice_age_days']) else 0,
            'sales_volatility': float(row['sales_volatility']) if pd.notna(row['sales_volatility']) else 0,
            'max_invoice_value': float(row['max_invoice_value']) if pd.notna(row['max_invoice_value']) else 0,
            'min_invoice_value': float(row['min_invoice_value']) if pd.notna(row['min_invoice_value']) else 0,
            'receipt_count': int(row['receipt_count']),
            'total_receipts': float(row['total_receipts'])
        }
        
        prob_risk = ml_engine.predict_credit_risk(features)
        
        level, color = "Reliable", "#4CAF50"
        if prob_risk < 0.3:
            level, color = "Reliable", "#4CAF50"
        elif prob_risk < 0.6:
            level, color = "Moderate Risk", "#FF9800"
        else:
            level, color = "High Risk", "#F44336"
            
        current_debt = float(row['current_debt'])
            
        data.append({
            "customer_name": row['customer_name'],
            "current_debt": current_debt,
            "credit_limit": float(row['credit_limit']) if row['credit_limit'] else 0,
            "risk_score": f"{prob_risk:.2f}",
            "risk_details": {"level": level, "color": color},
            "invoice_count": features['invoice_count'],
            "avg_invoice_age": round(features['avg_invoice_age_days'], 1)
        })
    
    data.sort(key=lambda x: float(x['risk_score']), reverse=True)
    return data

# المؤشر
# الصيغة
# التفسير الصيدلي
# مثال واقعي
# total_sales
# مجموع مبالغ الفواتير
# "إجمالي ما اشتراه العميل خلال سنتين"
# 12,000 ريال
# total_paid
# مجموع المبالغ المسددة
# "ما سدده فعليًا من المبلغ أعلاه"
# 10,500 ريال
# current_debt
# total_sales - total_paid
# "الدين المتبقي عليه الآن"
# 1,500 ريال
# avg_invoice_age_days
# متوسط أيام الفاتورة من اليوم
# "هل يسدد سريعًا أم يتأخر؟"
# 45 يومًا ← متأخر (المطلوب < 30 يومًا)
# sales_volatility
# الانحراف المعياري للمبالغ
# "هل مشترياته منتظمة أم متقلبة؟"
# 2,000 ← متقلب (يشتري 500 ريال ثم 5,000 ريال فجأة)
# receipt_count
# عدد الإيصالات النقدية
# "كم مرة سدد نقدًا؟"
# 15 مرة ← موثوق (يسدد غالبًا نقدًا)

# يحلل سلوك كل عميل باستخدام 10 مؤشرات مالية دقيقة، ويتنبأ باحتمال تعثره قبل وقوعه فعليًا — مما يمكّن الصيدلي من اتخاذ إجراءات وقائية (خفض الحد الائتماني، طلب سداد مسبق) لحماية الصيدلية من الخسائر المالية قبل أن تحدث! 💊🛡️💰