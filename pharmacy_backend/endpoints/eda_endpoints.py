# pharmacy_backend/endpoints/eda_endpoints.py
# تحليل البيانات الاستكشافية (EDA) لأنماط المبيعات
from fastapi import APIRouter, Query
from services.eda_service import analyze_sales_patterns

router = APIRouter(prefix="/eda", tags=["EDA"])

@router.get("/sales-patterns")
async def get_sales_patterns(days: int = Query(90, ge=30, le=365)):
    result = analyze_sales_patterns(days)
    return {"data": result}