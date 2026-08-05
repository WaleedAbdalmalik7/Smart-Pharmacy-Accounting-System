#هذا الملف سيحتوي فقط على الاستعلامات المخصصة لنماذج تعلم الآلة (Prophet و LightGBM).
# pharmacy_backend/repositories/ml_repository.py
from sqlalchemy import text
import pandas as pd
from connection.db_connection import engine

def get_training_data_for_stockout():
    """
جلب بيانات المبيعات التاريخية للأشهر الثلاثة الماضي لتدريب النموذج

لمعرفة كم يباع من هذا الصنف وكم مرة يباع  واختلافات البيع اي التشتت 
    """
    query = text("""
        SELECT s.item_id, it.item_name_arabic, 
               SUM(CAST(s.quantity AS FLOAT)) as total_sold,
               STDEV(CAST(s.quantity AS FLOAT)) as sales_std_dev, -- ميزة التقلب
               COUNT(*) as transaction_count,
               DATEDIFF(DAY, MIN(i.invoice_date), MAX(i.invoice_date)) as days_span
        FROM dbo.sales_detail_table s
        JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
        JOIN dbo.itemes_table it ON s.item_id = it.item_id
        WHERE i.invoice_date >= DATEADD(DAY, -90, GETDATE())
        GROUP BY s.item_id, it.item_name_arabic
    """)
    return pd.read_sql(query, engine)

def get_item_sales_history(item_id: int, days: int = 60):
    """جلب سلسلة زمنية لدواء معين لنموذج """
    query = text("""
        SELECT CAST(i.invoice_date AS DATE) AS ds, SUM(CAST(s.quantity AS FLOAT)) AS y
        FROM dbo.sales_detail_table s
        JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
        WHERE s.item_id = :item_id AND i.invoice_date >= DATEADD(DAY, -:days, GETDATE())
        GROUP BY CAST(i.invoice_date AS DATE)
        ORDER BY ds ASC
    """)
    # كإجمالي مبيعات، تقلب، عدد العمليات، فترة البيع
    return pd.read_sql(query, engine, params={"item_id": item_id, "days": days})

def get_sales_stats_for_dashboard():
    """
      جلب بيانات إحصائية لجميع الأصناف لاستخدامها في لوحة التحكم 
    """
    query = text("""
        SELECT s.item_id, 
               SUM(CAST(s.quantity AS FLOAT)) as total_sold,
               STDEV(CAST(s.quantity AS FLOAT)) as sales_std_dev,
               COUNT(*) as transaction_count
        FROM dbo.sales_detail_table s
        JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
        WHERE i.invoice_date >= DATEADD(DAY, -90, GETDATE())
        GROUP BY s.item_id
    """)
    return pd.read_sql(query, engine)

# - إجمالي الكمية المباعة
# - درجة تقلب المبيعات
# - عدد العمليات

from sqlalchemy import text
import pandas as pd
from connection.db_connection import engine


def get_demand_training_data():

    # جلب بيانات المبيعات لتدريب نموذج التوقع بطلبات الادوية واليوم الاسبوع
    query = text("""
    SELECT s.item_id, SUM(CAST(s.quantity AS FLOAT)) as quantity,
           DATEPART(WEEKDAY, i.invoice_date) as day_of_week
    FROM dbo.sales_detail_table s
    JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
    WHERE i.invoice_date >= DATEADD(MONTH, -6, GETDATE())
    GROUP BY s.item_id, DATEPART(WEEKDAY, i.invoice_date)
    """)
    return pd.read_sql(query, engine)

def get_credit_training_data():

    #جلب بيانات وتاريخ فواتيرهم للتنبؤ بمخاطر  سداد العملاء
    query = text("""
    SELECT 
        c.customer_id, ISNULL(c.credit_limit, 0) as credit_limit,
        ISNULL(SUM(CAST(s.total_amount AS FLOAT)), 0) as total_sales,
        ISNULL(SUM(CAST(s.paid_amount AS FLOAT)), 0) as total_paid,
        COUNT(DISTINCT s.sales_invoice_id) as invoice_count,
        AVG(DATEDIFF(DAY, s.invoice_date, GETDATE())) as avg_invoice_age_days,
        ISNULL(STDEV(CAST(s.total_amount AS FLOAT)), 0) as sales_volatility,
        MAX(CAST(s.total_amount AS FLOAT)) as max_invoice_value,
        MIN(CAST(s.total_amount AS FLOAT)) as min_invoice_value,
        ISNULL((SELECT COUNT(*) FROM dbo.receipt_voucher_table rv WHERE rv.customer_id = c.customer_id), 0) as receipt_count,
        ISNULL((SELECT SUM(CAST(rv.totle AS FLOAT)) FROM dbo.receipt_voucher_table rv WHERE rv.customer_id = c.customer_id), 0) as total_receipts,
        CASE WHEN MAX(DATEDIFF(DAY, s.invoice_date, GETDATE())) > 90 
                  AND SUM(CAST(s.total_amount AS FLOAT)) > SUM(CAST(s.paid_amount AS FLOAT))
                  AND SUM(CAST(s.total_amount AS FLOAT)) > 0 THEN 1 ELSE 0 END as is_defaulted
    FROM dbo.customer_tabel c
    LEFT JOIN dbo.sales_invoices_table s ON c.customer_id = s.customer_id AND s.invoice_date >= DATEADD(YEAR, -2, GETDATE())
    GROUP BY c.customer_id, c.credit_limit 
    HAVING COUNT(s.sales_invoice_id) > 0
    """)
    return pd.read_sql(query, engine)