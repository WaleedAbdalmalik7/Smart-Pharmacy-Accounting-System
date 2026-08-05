using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports.StockoutParts
{
    public static class StockoutKpiHtml
    {
        public static string Generate(int criticalCount, int warningCount, int safeCount)
        {
            return @"
<div class='row g-3 mb-4'>
    <div class='col-md-4'>
        <div class='card border-0 shadow-sm h-100' style='background: linear-gradient(135deg, #dc3545, #c82333); color: white;'>
            <div class='card-body text-center'>
                <div class='display-4 fw-bold'>" + criticalCount + @"</div>
                <div class='fs-5'><i class='bi bi-exclamation-triangle-fill'></i> أصناف حرجة</div>
                <small>نفاد خلال 7 أيام</small>
            </div>
        </div>
    </div>
    <div class='col-md-4'>
        <div class='card border-0 shadow-sm h-100' style='background: linear-gradient(135deg, #ffc107, #e0a800); color: #000;'>
            <div class='card-body text-center'>
                <div class='display-4 fw-bold'>" + warningCount + @"</div>
                <div class='fs-5'><i class='bi bi-exclamation-circle-fill'></i> تحت المراقبة</div>
                <small>نفاد خلال 30 يوم</small>
            </div>
        </div>
    </div>
    <div class='col-md-4'>
        <div class='card border-0 shadow-sm h-100' style='background: linear-gradient(135deg, #28a745, #1e7e34); color: white;'>
            <div class='card-body text-center'>
                <div class='display-4 fw-bold'>" + safeCount + @"</div>
                <div class='fs-5'><i class='bi bi-check-circle-fill'></i> أصناف آمنة</div>
                <small>مخزون كافٍ</small>
            </div>
        </div>
    </div>
</div>

<div class='alert alert-light border mb-4'>
    <h6 class='fw-bold mb-2'><i class='bi bi-info-circle'></i> دليل الألوان:</h6>
    <div class='d-flex gap-3'>
        <span class='badge bg-danger fs-6'>🔴 حرج (≤7 أيام)</span>
        <span class='badge bg-warning text-dark fs-6'>🟡 تحذير (≤30 يوم)</span>
        <span class='badge bg-success fs-6'>🟢 آمن (>30 يوم)</span>
    </div>
</div>";
        }
    }
}