//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace system_optemos.AI.Helpers.Reports.CreditParts
//{
//    public static class CreditKpiHtml
//    {
//        public static string Generate(int highRisk, int moderateRisk, int reliable, double totalDebt)
//        {
//            return @"
//<div class='row g-4 mb-4'>
//    <div class='col-md-3 col-sm-6'>
//        <div class='card kpi-card bg-danger text-white text-center h-100'>
//            <div class='card-body'>
//                <div class='display-4'>" + highRisk + @"</div>
//                <div class='small'>خطر عالي</div>
//                <i class='bi bi-exclamation-triangle fs-1 opacity-50'></i>
//            </div>
//        </div>
//    </div>
//    <div class='col-md-3 col-sm-6'>
//        <div class='card kpi-card bg-warning text-dark text-center h-100'>
//            <div class='card-body'>
//                <div class='display-4'>" + moderateRisk + @"</div>
//                <div class='small'>تحت المراقبة</div>
//                <i class='bi bi-eye fs-1 opacity-50'></i>
//            </div>
//        </div>
//    </div>
//    <div class='col-md-3 col-sm-6'>
//        <div class='card kpi-card bg-success text-white text-center h-100'>
//            <div class='card-body'>
//                <div class='display-4'>" + reliable + @"</div>
//                <div class='small'>موثوق</div>
//                <i class='bi bi-shield-check fs-1 opacity-50'></i>
//            </div>
//        </div>
//    </div>
//    <div class='col-md-3 col-sm-6'>
//        <div class='card kpi-card bg-primary text-white text-center h-100'>
//            <div class='card-body'>
//                <div class='display-4'>" + totalDebt.ToString("N0") + @"</div>
//                <div class='small'>إجمالي المديونية</div>
//                <i class='bi bi-cash-stack fs-1 opacity-50'></i>
//            </div>
//        </div>
//    </div>
//</div>";
//        }
//    }
//}