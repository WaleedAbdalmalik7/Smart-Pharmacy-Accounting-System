#يحتوي على الدوال الخاصة بتحليل المبيعات والأصناف الأكثر مبيعاً.
# pharmacy_backend/repositories/sales_repository.py
from sqlalchemy import text
import pandas as pd
from connection.db_connection import engine
# جلب بيانات المبيعات اليومية للدواء    
# تجميع  كل فواتير التي باعت الدواء بنفس اليوم في صف واحد  
def get_daily_sales(item_id: int, days: int = 365):
    query = text("""
    SELECT TOP (:days)
        CAST(i.invoice_date AS DATE) AS ds,
        SUM(CAST(s.quantity AS FLOAT)) AS y
    FROM dbo.sales_detail_table s
    JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
    WHERE s.item_id = :item_id
      AND i.invoice_date >= DATEADD(DAY, -:days, GETDATE())
      AND CAST(s.quantity AS FLOAT) > 0
    GROUP BY CAST(i.invoice_date AS DATE)
    ORDER BY ds ASC
    """)
    return pd.read_sql(query, engine, params={"item_id": item_id, "days": days})
 
#      يمنع ما يسمى SQL Injection (اختراق قاعدة البيانات).
# إذا أرسل شخص خبيث قيمة days تحتوي على أوامر برمجية خبيثة، فإن استخدام :days يجعل قاعدة البيانات تعتبرها "نصاً عادياً" ولا تنفذ كخطر، بينما دمج النص مباشرة قد ينفذ الأمر كـ "أمر برمجي".
   
def get_top_items(limit: int = 50):
    query = text("""
    SELECT TOP (:limit) s.item_id, SUM(CAST(s.quantity AS FLOAT)) AS total_sold
    FROM dbo.sales_detail_table s
    JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
    WHERE i.invoice_date >= DATEADD(DAY, -90, GETDATE())
    GROUP BY s.item_id
    ORDER BY total_sold DESC
    """)
    return pd.read_sql(query, engine, params={"limit": limit})
# هذه الدالة تجلب أعلى الأصناف مبيعاً في آخر 90 يومًا، مما يساعد في التركيز على الأصناف الأكثر أهمية عند تحليل المخزون والتنبؤ بالطلب.
def get_global_top_items(limit: int = 10):
    query = text("""
        SELECT TOP (:limit) 
            s.item_id, 
            i.item_name_arabic, 
            (
                (SUM(CASE WHEN DATEDIFF(MONTH, GETDATE(), inv.invoice_date) = -1 THEN s.quantity ELSE 0 END) * 0.5) +
                (SUM(CASE WHEN DATEDIFF(MONTH, GETDATE(), inv.invoice_date) = -2 THEN s.quantity ELSE 0 END) * 0.3) +
                (SUM(CASE WHEN DATEDIFF(MONTH, GETDATE(), inv.invoice_date) < -2 THEN s.quantity ELSE 0 END) * 0.2)
            ) as total_sold
        FROM dbo.sales_detail_table s
        JOIN dbo.itemes_table i ON s.item_id = i.item_id
        JOIN dbo.sales_invoices_table inv ON s.sales_invoice_id = inv.sales_invoice_id
        WHERE inv.invoice_date >= DATEADD(YEAR, -1, GETDATE())
        GROUP BY s.item_id, i.item_name_arabic
        ORDER BY total_sold DESC
    """)
    return pd.read_sql(query, engine, params={"limit": limit})



#  الدالة الجديدة المضافة للتحليل الإحصائي 
def get_overall_sales_analysis(days: int):
    query = text("""
    SELECT CAST(i.invoice_date AS DATE) AS sale_date, SUM(CAST(s.quantity AS FLOAT)) AS total_quantity
    FROM dbo.sales_detail_table s
    JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
    WHERE i.invoice_date >= DATEADD(DAY, -:days, GETDATE())
      AND CAST(s.quantity AS FLOAT) > 0
    GROUP BY CAST(i.invoice_date AS DATE)
    ORDER BY sale_date ASC
    """)
    return pd.read_sql(query, engine, params={"days": days})
