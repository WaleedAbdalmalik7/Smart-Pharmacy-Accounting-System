# pharmacy_backend/connection/db_connection.py
#هنا مكاتب الاتصال بقاعدة البيانات عبر المحرك engine من SQLAlchemy. هذا الملف مسؤول عن إنشاء الاتصال بقاعدة البيانات باستخدام الإعدادات الموجودة في config.py.
from sqlalchemy import create_engine, text
from sqlalchemy.pool import QueuePool  # هنا يسهل عملية فتح واغلاق قاعدة البيانات وهو الذي يدير الاتصالات
from config import DB_SERVER, DB_NAME, DB_USER, DB_PASSWORD, DB_DRIVER

conn_str = (
    f"mssql+pyodbc://@"
    f"{DB_SERVER}/{DB_NAME}?"
    f"driver={DB_DRIVER}&TrustServerCertificate=yes&Trusted_Connection=yes"
)

engine = create_engine(conn_str, poolclass=QueuePool, pool_size=5, max_overflow=10)