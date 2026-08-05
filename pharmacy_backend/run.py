#!/usr/bin/env python3

import uvicorn
import sys
import os

# إضافة المسار الحالي إلى sys.path
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

if __name__ == "__main__":
    print("🚀 بدء تشغيل نظام الصيدلية الذكي...")
    print(f"📊 Python: {sys.version}")
    print(f"🔗 الخادم: http://localhost:8000")
    print(f"📚 التوثيق: http://localhost:8000/docs")
    print("=" * 50)
    
    uvicorn.run(
        "main:app",
        host="0.0.0.0",
        port=8000,
        reload=True,
        log_level="info",
        workers=1
    )