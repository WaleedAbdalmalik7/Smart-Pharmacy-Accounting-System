# pharmacy_backend/database.py

# استدعاء كود الاتصال بقاعدة البيانات
from connection.db_connection import engine

# هذه استدعاء لدالة التنبؤ بالمبيعات 
#بيانات المبيعات اليومية واعلى صنف بيع
from repositories.sales_repository import (
    get_daily_sales, 
    get_top_items
)
#جلب بياات المخزون الحالي وجلب  الأصناف المنتهية الصلاحية جلب وجميع الأدوية 
from repositories.inventory_repository import (
    get_current_stock, 
    get_expiry_items, 
    get_all_drugs
)
#جلب مبيعات الاصناف للفئة وجميع مبيعات  الفئة 
from repositories.category_repository import (
    get_category_daily_sales, 
    get_all_categories
)
# هذه من اجل الذي يستدعيها يعرف انه سوف يستخدم هذن فقط ومابيعرف بقية الاكواد في الملف 
__all__ = [
    'engine', 'SimpleDB',
    'get_daily_sales', 'get_top_items',
    'get_current_stock', 'get_expiry_items', 'get_all_drugs',
    'get_category_daily_sales', 'get_all_categories'
]

# هذا الكلاس يحتوي على الدوال التي نستدعيها في الملفات الالخرى
class SimpleDB:
    
    def __init__(self):
        pass

    def get_substitutes(self, item_id):
        from repositories.inventory_repository import get_substitutes
        return get_substitutes(item_id)

    def get_global_top_items(self, limit: int = 10):
        from repositories.sales_repository import get_global_top_items
        return get_global_top_items(limit)

    def get_category_market_analysis(self):
        from repositories.category_repository import get_category_market_analysis
        return get_category_market_analysis()

    def get_customer_credit_analysis_ml(self, ml_engine):
        from repositories.customer_repository import get_customer_credit_analysis_ml
        return get_customer_credit_analysis_ml(ml_engine)