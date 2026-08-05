//using System.Text;
//using Newtonsoft.Json.Linq;
//using PharmacyFrontend.Helpers.Constants;

//namespace PharmacyFrontend.Helpers.Financial
//{
//    public static class FinancialLossReport
//    {
//        public static string Generate(JToken lossData)
//        {
//            if (lossData == null || lossData["summary"] == null || lossData["details"] == null)
//            {
//                return "<div style='text-align:center; padding:20px; color:#777;'>لا توجد تحليلات للخسارة المالية حالياً.</div>";
//            }

//            var summary = lossData["summary"];
//            var details = lossData["details"];

//            double highRiskSum = 0;
//            double lowRiskSum = 0;

//            foreach (var item in details)
//            {
//                double prob = item["probability"].Value<double>();
//                double loss = item["expected_loss"].Value<double>();
//                if (prob > 0.7)
//                    highRiskSum += loss;
//                else
//                    lowRiskSum += loss;
//            }

//            string reportHeader = $@"
//<div style='background: linear-gradient(135deg, {HtmlColors.PrimaryColor}, {HtmlColors.Purple}); color: white; padding: 20px; border-radius: 12px; box-shadow: 0 4px 15px rgba(0,0,0,0.2); margin-bottom: 25px;'>
//    <h2 style='margin:0 0 15px 0; font-size:22px;'>📊 تقرير إدارة المخاطر المالية (VaR)</h2>
//    <div style='display:flex; gap:20px; flex-wrap:wrap;'>
//        <div style='flex:1; background:rgba(255,255,255,0.1); padding:15px; border-radius:8px;'>
//            <div style='font-size:12px; opacity:0.8;'>إجمالي الخسارة المتوقعة (المتوسط)</div>
//            <div style='font-size:28px; font-weight:bold;'>{summary["total_expected_loss"]:N0} ريال</div>
//        </div>
//        <div style='flex:1; background:rgba(255,255,255,0.1); padding:15px; border-radius:8px;'>
//            <div style='font-size:12px; opacity:0.8;'>أسوأ سيناريو (95% احتمال)</div>
//            <div style='font-size:28px; font-weight:bold; color:#ef5350;'>{summary["total_var_95"]:N0} ريال</div>
//        </div>
//        <div style='flex:1; background:rgba(255,255,255,0.1); padding:15px; border-radius:8px;'>
//            <div style='font-size:12px; opacity:0.8;'>عدد الأصناف المعرضة للخطر</div>
//            <div style='font-size:28px; font-weight:bold; color:#ffca28;'>{summary["items_at_risk"]}</div>
//        </div>
//    </div>
//</div>";

//            string pieChartHtml = $@"
//<div style='height: 300px; width: 60%; margin: 20px auto; position: relative;'>
//    <canvas id='riskPieChart'></canvas>
//</div>
//<script>
//    (function() {{
//        var ctx = document.getElementById('riskPieChart');
//        if (ctx) {{
//            new Chart(ctx, {{
//                type: 'doughnut',
//                data: {{
//                    labels: ['خطر عالي (>70%)', 'خطر منخفض/متوسط'],
//                    datasets: [{{
//                        data: [{highRiskSum}, {lowRiskSum}],
//                        backgroundColor: ['{HtmlColors.Red}', '{HtmlColors.Yellow}'],
//                        borderWidth: 2
//                    }}]
//                }},
//                options: {{
//                    responsive: true,
//                    maintainAspectRatio: false,
//                    plugins: {{
//                        legend: {{ position: 'right' }},
//                        title: {{ display: true, text: 'توزيع قيمة الخسارة حسب مستوى الخطورة' }}
//                    }}
//                }}
//            }});
//        }}
//    }})();
//</script>";

//            return reportHeader + pieChartHtml;
//        }
//    }
//}

using System.Text;
using Newtonsoft.Json.Linq;

namespace PharmacyFrontend.Helpers.Financial
{
    public static class FinancialLossReport
    {
        public static string Generate(JToken lossData)
        {
            if (lossData == null || lossData["summary"] == null || lossData["details"] == null)
            {
                return "<div class='alert alert-warning text-center'><i class='bi bi-exclamation-circle'></i> لا توجد تحليلات للخسارة المالية حالياً.</div>";
            }

            var summary = lossData["summary"];
            var details = lossData["details"];

            double highRiskSum = 0;
            double lowRiskSum = 0;

            foreach (var item in details)
            {
                double prob = item["probability"].Value<double>();
                double loss = item["expected_loss"].Value<double>();
                if (prob > 0.7)
                    highRiskSum += loss;
                else
                    lowRiskSum += loss;
            }

            string reportHeader = @"
<div class='card border-0 shadow-lg mb-4' style='background: linear-gradient(135deg, #1a237e, #311b92); color: white;'>
    <div class='card-body'>
        <h4 class='card-title mb-4'><i class='bi bi-shield-lock'></i> تقرير إدارة المخاطر المالية (VaR)</h4>
        <div class='row g-3'>
            <div class='col-md-4'>
                <div class='p-3 rounded' style='background: rgba(255,255,255,0.1);'>
                    <div class='small opacity-75'>إجمالي الخسارة المتوقعة</div>
                    <div class='fs-2 fw-bold'>" + string.Format("{0:N0}", summary["total_expected_loss"]) + @" <small>ريال</small></div>
                </div>
            </div>
            <div class='col-md-4'>
                <div class='p-3 rounded' style='background: rgba(255,255,255,0.1);'>
                    <div class='small opacity-75'>أسوأ سيناريو (95%)</div>
                    <div class='fs-2 fw-bold text-warning'>" + string.Format("{0:N0}", summary["total_var_95"]) + @" <small>ريال</small></div>
                </div>
            </div>
            <div class='col-md-4'>
                <div class='p-3 rounded' style='background: rgba(255,255,255,0.1);'>
                    <div class='small opacity-75'>أصناف في خطر</div>
                    <div class='fs-2 fw-bold text-info'>" + summary["items_at_risk"] + @"</div>
                </div>
            </div>
        </div>
    </div>
</div>";

            string pieChartHtml = @"
<div class='card shadow-sm'>
    <div class='card-body'>
        <h5 class='card-title text-center mb-4'>توزيع الخسارة حسب المخاطر</h5>
        <div style='height: 300px; max-width: 500px; margin: 0 auto;'>
            <canvas id='riskPieChart'></canvas>
        </div>
    </div>
</div>

<script>
    (function() {
        var ctx = document.getElementById('riskPieChart');
        if (ctx) {
            new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: ['خطر عالي (>70%)', 'خطر منخفض/متوسط'],
                    datasets: [{
                        data: [" + highRiskSum + @", " + lowRiskSum + @"],
                        backgroundColor: ['#dc3545', '#ffc107'],
                        borderWidth: 3,
                        borderColor: '#fff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    cutout: '60%',
                    plugins: {
                        legend: { 
                            position: 'bottom',
                            labels: { font: { size: 14 }, padding: 20 }
                        }
                    }
                }
            });
        }
    })();
</script>";

            return reportHeader + pieChartHtml;
        }
    }
}