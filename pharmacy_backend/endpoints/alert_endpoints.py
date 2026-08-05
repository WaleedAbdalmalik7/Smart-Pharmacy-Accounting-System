# pharmacy_backend/endpoints/alert_endpoints.py
# نقاط النهاية الخاصة بالتنبيهات نفاد المخزون، انتهاء الصلاحية
from fastapi import APIRouter, Query
# APIRouter هو أداة من FastAPI لتنظيم نقاط النهاية في مجموعات منطقية  مما يجعل الكود أكثر تنظيماً وقابلية للصيانة.
# Query تُستخدم لتعريف معلمات الاستعلام (query parameters) في نقاط النهاية، مما يسمح للمستخدمين بتمرير قيم لتخصيص الاستجابة، مثل تحديد عدد الأيام في تنبيهات نفاد المخزون أو انتهاء الصلاحية.
from services.simple_alerts import get_low_stock_alerts, get_expiry_alerts
# prefix="/alerts" يعني أن جميع نقاط النهاية في هذا الراوتر ستبدأ بـ "/alerts"، مما يجعلها منظمة تحت مسار واحد. 
# tags=["Alerts"] يستخدم لتصنيف هذه النقاط في وثائق API التفاعلية (مثل Swagger UI) لتسهيل العثور عليها وفهم وظيفتها.
router = APIRouter(prefix="/alerts", tags=["Alerts"])

@router.get("/low-stock")
async def low_stock_alerts(threshold_days: int = Query(7)):
    alerts = get_low_stock_alerts(threshold_days)
    return {"data": alerts}

@router.get("/expiry")
async def expiry_alerts(days_threshold: int = Query(30)):
    alerts = get_expiry_alerts(days_threshold)
    return {"data": alerts}