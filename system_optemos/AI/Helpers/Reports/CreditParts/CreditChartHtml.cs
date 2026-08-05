//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace system_optemos.AI.Helpers.Reports.CreditParts
//{
//    public static class CreditChartHtml
//    {
//        public static string Generate(int highRisk, int moderateRisk, int reliable)
//        {
//            return @"
//<div class='card shadow-sm mb-4'>
//    <div class='card-header bg-primary text-white'>
//        <h5 class='mb-0'><i class='bi bi-pie-chart'></i> توزيع مخاطر العملاء</h5>
//    </div>
//    <div class='card-body'>
//        <div style='height: 300px; max-width: 500px; margin: 0 auto;'>
//            <canvas id='riskChart'></canvas>
//        </div>
//    </div>
//</div>

//<script>
//    const ctx = document.getElementById('riskChart').getContext('2d');
//    new Chart(ctx, {
//        type: 'doughnut',
//        data: {
//            labels: ['خطر عالي', 'تنبيه', 'موثوق'],
//            datasets: [{
//                data: [" + highRisk + @", " + moderateRisk + @", " + reliable + @"],
//                backgroundColor: ['#dc3545', '#ffc107', '#198754'],
//                borderWidth: 3,
//                borderColor: '#fff'
//            }]
//        },
//        options: {
//            responsive: true,
//            maintainAspectRatio: false,
//            cutout: '65%',
//            plugins: {
//                legend: { position: 'bottom', labels: { padding: 20, font: { size: 14 } } },
//                title: { display: true, text: 'نموذج XGBoost AI', font: { size: 16 } }
//            }
//        }
//    });
//</script>";
//        }
//    }
//}