#يحتوي على دوال التصنيفات وتحليل السوق حسب الفئة.
# pharmacy_backend/repositories/category_repository.py
from sqlalchemy import text
import pandas as pd
from connection.db_connection import engine

def get_category_daily_sales(category_id: int, days: int = 180):
    query = text("""
    SELECT TOP (:days)
        CAST(i.invoice_date AS DATE) AS ds,
        SUM(CAST(s.quantity AS FLOAT)) AS y
    FROM dbo.sales_detail_table s
    JOIN dbo.sales_invoices_table i ON s.sales_invoice_id = i.sales_invoice_id
    JOIN dbo.itemes_table it ON s.item_id = it.item_id
    JOIN dbo.pharmaceutical_group pg ON it.group_id = pg.group_id
    WHERE pg.group_id = :category_id
          AND i.invoice_date >= DATEADD(DAY, -:days, GETDATE())
    GROUP BY CAST(i.invoice_date AS DATE)
    ORDER BY ds ASC
    """)
    return pd.read_sql(query, engine, params={"category_id": category_id, "days": days})

def get_all_categories():
    query = text("SELECT group_id, group_name_arabic FROM dbo.pharmaceutical_group ORDER BY group_name_arabic")
    return pd.read_sql(query, engine)

def get_category_market_analysis():
    query_dom = text("""
        SELECT TOP 1 pg.group_id, pg.group_name_arabic, SUM(CAST(s.quantity AS FLOAT)) as cat_total_sold
        FROM dbo.sales_detail_table s
        JOIN dbo.itemes_table i ON s.item_id = i.item_id
        JOIN dbo.pharmaceutical_group pg ON i.group_id = pg.group_id
        JOIN dbo.sales_invoices_table inv ON s.sales_invoice_id = inv.sales_invoice_id
        WHERE inv.invoice_date >= DATEADD(MONTH, -3, GETDATE())
        GROUP BY pg.group_id, pg.group_name_arabic
        ORDER BY cat_total_sold DESC
    """)
    df_dom = pd.read_sql(query_dom, engine)
    dominant_category = df_dom.iloc[0].to_dict() if not df_dom.empty else None

    query_cats = text("""
        SELECT 
                pg.group_id, 
                pg.group_name_arabic,
                i.item_id,
                i.item_name_arabic,
                SUM(CAST(s.quantity AS FLOAT)) as item_sold,
                ROW_NUMBER() OVER (PARTITION BY pg.group_id ORDER BY SUM(CAST(s.quantity AS FLOAT)) DESC) as rn
        FROM dbo.sales_detail_table s
        JOIN dbo.itemes_table i ON s.item_id = i.item_id
        JOIN dbo.pharmaceutical_group pg ON i.group_id = pg.group_id
        JOIN dbo.sales_invoices_table inv ON s.sales_invoice_id = inv.sales_invoice_id
        WHERE inv.invoice_date >= DATEADD(MONTH, -3, GETDATE())
        GROUP BY pg.group_id, pg.group_name_arabic, i.item_id, i.item_name_arabic
        ORDER BY pg.group_id, item_sold DESC
    """)
    df_cats = pd.read_sql(query_cats, engine)
    
    top_per_category = {}
    if not df_cats.empty:
        df_top5 = df_cats[df_cats['rn'] <= 5]
        top_per_category = df_top5.groupby('group_name_arabic').apply(
            lambda x: x[['item_name_arabic', 'item_sold']].to_dict(orient='records')
        ).to_dict()

    return {
        "dominant_category": dominant_category,
        "top_5_per_category": top_per_category
    }


# {
#   "dominant_category": {
#     "group_id": 105,
#     "group_name_arabic": "أدوية السكري",
#     "cat_total_sold": 4850.0
#   },
#   "top_5_per_category": {
#     "أدوية السكري": [
#       {"item_name_arabic": "ميتفورمين 500مغ", "item_sold": 2000.0},
#       {"item_name_arabic": "أنسولين سريع", "item_sold": 1500.0},
#       {"item_name_arabic": "جلوكوفاج 850مغ", "item_sold": 800.0},
#       {"item_name_arabic": "أكتوسبلاج", "item_sold": 350.0},
#       {"item_name_arabic": "ليفتيمير", "item_sold": 200.0}
#     ],
#     "مضادات الحيوية": [
#       {"item_name_arabic": "أموكسيسيلين 500مغ", "item_sold": 1800.0},
#       {"item_name_arabic": "أزيثرومايسين 500مغ", "item_sold": 1200.0},
#       ...
#     ],
#     "مسكنات الألم": [
#       {"item_name_arabic": "باراسيتامول 500مغ", "item_sold": 3500.0},
#      
#     ]
#   }
# }