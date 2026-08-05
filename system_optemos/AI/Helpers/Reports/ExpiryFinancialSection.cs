using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using system_optemos.AI.Helpers.Financial;

namespace system_optemos.AI.Helpers.Reports
{

    public static class ExpiryFinancialSection
    {
        public static string Generate(JToken lossData)
        {
            if (lossData == null || lossData["error"] != null) return "";

            // استدعاء التقرير المالي من ملف آخر
            string financialContent = FinancialLossReport.Generate(lossData);

            return $@"
        <div id='section-financial' class='report-section'>
            <div class='d-flex justify-content-between align-items-center mb-3'>
                <h4 class='text-primary mb-0'><i class='bi bi-graph-down-arrow'></i> تقرير المخاطر المالية</h4>
                <button class='btn btn-primary export-btn btn-sm' onclick=""prepareAndPrint('financial')"">
                    <i class='bi bi-printer'></i> تصدير القسم
                </button>
            </div>
            {financialContent}
        </div>";
        }
    }
}