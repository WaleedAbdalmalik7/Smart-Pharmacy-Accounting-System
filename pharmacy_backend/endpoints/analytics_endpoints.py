# pharmacy_backend/endpoints/analytics_endpoints.py
# نقاط النهاية الخاصة بالتحليلات المتقدمة (تنبؤ نفاد المخزون، تحليل الائتمان، تحليل السوق، الخسائر المالية)
#  BackgroundTasks من FastAPI تُستخدم لتشغيل مهام في الخلفية دون تجميد السيرفر أثناء تنفيذ عمليات طويلة الأمد مثل تدريب النماذج أو تحليل البيانات الكبيرة. هذا يسمح للسيرفر بالاستمرار في الاستجابة لطلبات أخرى أثناء تنفيذ المهمة الثقيلة في الخلفية.
from fastapi import APIRouter, Query, BackgroundTasks  
from sqlalchemy import text
import pandas as pd
from database import engine, SimpleDB
from services.ml_service import ml_engine 
from services.advanced_loss_service import run_monte_carlo_risk_analysis 
from services.hybrid_stockout_service import stockout_engine

router = APIRouter(prefix="/analytics", tags=["اعدادات التحليلات الذكية للمخزوون والائتمان والخسائر المالية"])


@router.get("/customer-credit-analysis")
def credit_analysis():
    """
   
    """
    db = SimpleDB()
    # سيتم تنفيذ الاستعلامات وحسابات الذكاء الاصطناعي داخل الدالة التالية
    data = db.get_customer_credit_analysis_ml(ml_engine)
    return {"data": data}

# دالّة لتحليل الطلب العالمي على الأصناف، تعرض أعلى الأصناف مبيعًا في آخر 90 يومًا، مما يساعد الصيدلي على فهم الاتجاهات الحالية في السوق واتخاذ قرارات مستنيرة بشأن المخزون والتسعير.
@router.get("/global-demand")
def global_demand(limit: int = 10):
    db = SimpleDB()
    df = db.get_global_top_items(limit)
    return {"data": df.to_dict(orient='records')}
# دالة الطلب حسب الفئة
@router.get("/category-wise-demand")
def category_wise_demand():
    db = SimpleDB()
    analysis = db.get_category_market_analysis()
    return {"data": analysis}
# قائمة الفئات 
@router.get("/categories-list")
def list_categories():
    db = SimpleDB()
    from database import get_all_categories
    df = get_all_categories()
    return {"data": df.to_dict(orient="records")}
# التنبؤ بالخسارة المالية
@router.get("/financial-loss")
def get_financial_loss_forecast(months_ahead: int = Query(6)):
    data = run_monte_carlo_risk_analysis(months_ahead)
    return {"data": data}


@router.get("/train-financial-models")
def train_financial_models():
    """
    تدريب نماذج المالية (وضع التشخيص: متزامن للكشف عن الأخطاء)
    """
    # print(" [API] Received request to train models synchronously...")
    
    try:
       
        ml_engine.train_models()
        
    
        if ml_engine.credit_model is not None and ml_engine.scaler is not None:
            return {
                "message": "تم تدريب النماذج بنجاح وتفعيلها",
                "status": "success",
                "details": "Model is now active."
            }
        else:
          
            return {
                "message": "انتهى التدريب ولكن النموذج غير مكتمل (قد تكون البيانات غير كافية)",
                "status": "warning",
                "details": "Check server logs for 'Insufficient credit data'"
            }
            
    except Exception as e:

        import traceback
        traceback.print_exc()
        
   
        from fastapi import HTTPException
        raise HTTPException(status_code=500, detail=str(e))