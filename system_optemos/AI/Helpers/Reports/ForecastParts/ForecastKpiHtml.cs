using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports.ForecastParts
{
    public static class ForecastKpiHtml
    {
        public static string Generate(double totalPred, double totalUp, double totalLow)
        {
            return $@"
<div class='row g-3 mb-4'>
    <div class='col-md-4'>
        <div class='card kpi-card bg-primary text-white h-100'>
            <div class='card-body text-center'>
                <h6 class='card-title'><i class='bi bi-calculator'></i> إجمالي التوقعات</h6>
                <h3 class='mb-0'>{totalPred:N0}</h3>
                <small>الكمية المتوقعة</small>
            </div>
        </div>
    </div>
    <div class='col-md-4'>
        <div class='card kpi-card bg-success text-white h-100'>
            <div class='card-body text-center'>
                <h6 class='card-title'><i class='bi bi-arrow-up-circle'></i> أفضل سيناريو</h6>
                <h3 class='mb-0'>{totalUp:N0}</h3>
                <small>الحد الأعلى</small>
            </div>
        </div>
    </div>
    <div class='col-md-4'>
        <div class='card kpi-card bg-danger text-white h-100'>
            <div class='card-body text-center'>
                <h6 class='card-title'><i class='bi bi-arrow-down-circle'></i> أسوأ سيناريو</h6>
                <h3 class='mb-0'>{totalLow:N0}</h3>
                <small>الحد الأدنى</small>
            </div>
        </div>
    </div>
</div>";
        }
    }
}