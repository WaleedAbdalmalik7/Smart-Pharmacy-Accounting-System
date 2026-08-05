#يحتوي على دوال المخزون، البدائل، وصلاحية الأدوية

# pharmacy_backend/repositories/inventory_repository.py
from sqlalchemy import text
import pandas as pd
from connection.db_connection import engine

def get_current_stock():
    """جلب الكميات المتبقية في المخزون لكل صنف"""
    query = text("""
    SELECT i.item_id, i.item_name_arabic, ISNULL(SUM(inv.quantity), 0) as current_stock
    FROM dbo.itemes_table i
    LEFT JOIN dbo.inventory_table inv ON i.item_id = inv.item_id
    GROUP BY i.item_id, i.item_name_arabic
    """)
    return pd.read_sql(query, engine)

def get_expiry_items(days_threshold: int = 30):
    query = text("""
        SELECT
            ib.item_id,
            ISNULL(i.item_name_arabic, ISNULL(i.item_name_english, 'صنف رقم: ' + CAST(ib.item_id AS VARCHAR(20)))) as item_name_arabic,
            ISNULL(MAX(p.price_of_sale), 0) as selling_price,
            MIN(ib.expiry_date) as expiry_date, 
            SUM(ib.quantity) as total_quantity, 
            DATEDIFF(DAY, GETDATE(), MIN(ib.expiry_date)) AS days_left
        FROM dbo.item_batches ib
        JOIN dbo.itemes_table i ON ib.item_id = i.item_id
        LEFT JOIN dbo.price_table p ON ib.item_id = p.item_id
        WHERE ib.expiry_date BETWEEN GETDATE() AND DATEADD(DAY, :days_threshold, GETDATE())
              AND ib.quantity > 0
        GROUP BY ib.item_id, i.item_name_arabic, i.item_name_english
        ORDER BY days_left
    """)
    return pd.read_sql(query, engine, params={"days_threshold": days_threshold})
#    item_id  item_name_arabic  selling_price  expiry_date  total_quantity  days_left
# 0     1052      أنسولين 100وحدة           45.0   2026-02-15              15          3
# 1     2087   أموكسيسيلين 500مغ           28.0   2026-02-20              40          8
# 2     3045  باراسيتامول 500مغ           12.0   2026-03-09             200         25

def get_all_drugs():
    query = text("SELECT item_id, item_name_arabic FROM dbo.itemes_table ORDER BY item_name_arabic")
    return pd.read_sql(query, engine)

def get_substitutes(item_id):
    query = text("""
        SELECT i.item_id, i.item_name_arabic, ISNULL(SUM(inv.quantity), 0) as available_stock
        FROM dbo.itemes_table i
        LEFT JOIN dbo.inventory_table inv ON i.item_id = inv.item_id
        WHERE i.group_id = (SELECT group_id FROM dbo.itemes_table WHERE item_id = :item_id)
          AND i.item_id != :item_id
        GROUP BY i.item_id, i.item_name_arabic
        HAVING ISNULL(SUM(inv.quantity), 0) > 0
    """)
    return pd.read_sql(query, engine, params={"item_id": item_id})