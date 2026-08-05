# pharmacy_backend/endpoints/stockout_endpoints.py
 
from fastapi import APIRouter, Query, BackgroundTasks 
from services.hybrid_stockout_service import stockout_engine


router = APIRouter(prefix="/analytics", tags=["التحليلات الذكية للمخزون ونقاط النفاد لحركة المخزون"])


@router.get("/train-models")
def train_stockout_models(background_tasks: BackgroundTasks):
    """
    زر إعادة تدريب نماذج المخزون. يعمل في الخلفية.
    """
    
    def run_training_process():
    
        stockout_engine.train_models() # تدريب محرك المخزون
        
     
        # ml_engine.train_models() 
        
        print("✅ انتهى التدريب في الخلفية.")

    # إضافة المهمة للخلفية
    background_tasks.add_task(run_training_process)
    
    return {
        "message": "تم بدء عملية تدريب نماذج المخزون بنجاح.\nيتم التدريب في الخلفية. يرجى الانتظار دقيقة ثم اضغط 'تحديث التنبؤات'.",
        "status": "success"
    }

@router.get("/dashboard")
def get_stockout_dashboard(threshold_days: int = Query(30, ge=7, le=365), risk_filter: str = Query('all')):

    data = stockout_engine.predict_dashboard(threshold_days, risk_filter)
    return data