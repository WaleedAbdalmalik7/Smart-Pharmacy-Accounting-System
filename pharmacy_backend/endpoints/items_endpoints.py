# pharmacy_backend/endpoints/items_endpoints.py
# نقاط النهاية الخاصة بالأصناف (قائمة الأصناف، تفاصيل الصنف، تحليل الطلب حسب الفئة، الخ)
from fastapi import APIRouter
from database import get_all_drugs
import pandas as pd

router = APIRouter(prefix="/drugs", tags=["Items"])

@router.get("/list")
def list_items():

    df = get_all_drugs()
    return {"data": df.to_dict(orient="records")}