using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using system_optemos.AI.Helpers.Core;

namespace system_optemos.AI.Helpers.Reports
{
    public static class EDAReport
    {
        /// <summary>
        /// توليد تقرير يحتوي على تحليل يومي وشهري معاً في نفس الصفحة
        /// </summary>
        public static string GenerateCombinedReport(string title, JToken dailyData, JToken monthlyData, string summary = "")
        {
           
            StringBuilder dailyLabels = new StringBuilder();
            StringBuilder dailyValues = new StringBuilder();

            foreach (var item in dailyData)
            {
                dailyLabels.Append($"'{item["day_name"]}',");
                dailyValues.Append($"{item["total_quantity"]},");
            }

            StringBuilder monthlyLabels = new StringBuilder();
            StringBuilder monthlyValues = new StringBuilder();

            foreach (var item in monthlyData)
            {
                monthlyLabels.Append($"'{item["month_name"]}',");
                monthlyValues.Append($"{item["total_quantity"]},");
            }

            string dl = dailyLabels.ToString().TrimEnd(',');
            string dv = dailyValues.ToString().TrimEnd(',');
            string ml = monthlyLabels.ToString().TrimEnd(',');
            string mv = monthlyValues.ToString().TrimEnd(',');

            string summaryBox = string.IsNullOrEmpty(summary) ? "" :
                $"<div class='alert alert-info'><i class='bi bi-info-circle'></i> {summary}</div>";

            string script = $@"
<div class='row'>
    <!-- الرسم البياني اليومي -->
    <div class='col-md-6 mb-4'>
        <div class='chart-card'>
            <h4 class='chart-title'><i class='bi bi-calendar-week'></i> التحليل اليومي</h4>
            <div class='chart-container'>
                <canvas id='dailyChart'></canvas>
            </div>
        </div>
    </div>
    
    <!-- الرسم البياني الشهري -->
    <div class='col-md-6 mb-4'>
        <div class='chart-card'>
            <h4 class='chart-title'><i class='bi bi-calendar-month'></i> التحليل الشهري</h4>
            <div class='chart-container'>
                <canvas id='monthlyChart'></canvas>
            </div>
        </div>
    </div>
</div>

<script>
    // الرسم البياني اليومي (أعمدة)
    var ctxDaily = document.getElementById('dailyChart');
    new Chart(ctxDaily, {{
        type: 'bar',
        data: {{ 
            labels: [{dl}], 
            datasets: [{{
                label: 'إجمالي الكمية اليومية', 
                data: [{dv}], 
                backgroundColor: '#1a237e',
                borderColor: '#1a237e',
                borderWidth: 1,
                borderRadius: 5,
                barPercentage: 0.6
            }}] 
        }},
        options: {{ 
            responsive: true, 
            maintainAspectRatio: false,
            plugins: {{
                legend: {{ display: true, position: 'top' }}
            }},
            scales: {{ 
                y: {{ 
                    beginAtZero: true,
                    grid: {{ color: '#e9ecef' }},
                    ticks: {{ font: {{ family: 'Segoe UI' }} }}
                }},
                x: {{
                    grid: {{ display: false }},
                    ticks: {{ font: {{ family: 'Segoe UI' }} }}
                }}
            }} 
        }} 
    }});

    // الرسم البياني الشهري (خطي)
    var ctxMonthly = document.getElementById('monthlyChart');
    new Chart(ctxMonthly, {{
        type: 'line',
        data: {{ 
            labels: [{ml}], 
            datasets: [{{
                label: 'إجمالي الكمية الشهرية', 
                data: [{mv}], 
                backgroundColor: 'rgba(76, 175, 80, 0.2)',
                borderColor: '#4caf50',
                borderWidth: 2,
                fill: true,
                tension: 0.4,
                pointBackgroundColor: '#4caf50',
                pointBorderColor: '#fff',
                pointBorderWidth: 2,
                pointRadius: 5
            }}] 
        }},
        options: {{ 
            responsive: true, 
            maintainAspectRatio: false,
            plugins: {{
                legend: {{ display: true, position: 'top' }}
            }},
            scales: {{ 
                y: {{ 
                    beginAtZero: true,
                    grid: {{ color: '#e9ecef' }},
                    ticks: {{ font: {{ family: 'Segoe UI' }} }}
                }},
                x: {{
                    grid: {{ display: false }},
                    ticks: {{ font: {{ family: 'Segoe UI' }} }}
                }}
            }} 
        }} 
    }});
</script>";

            return HtmlBase.GenerateBaseHtml(title, script, summaryBox);
        }

      
//        public static string Generate(string title, JToken data, string summary = "")
//        {
//            StringBuilder labels = new StringBuilder();
//            StringBuilder values = new StringBuilder();

//            foreach (var item in data)
//            {
//                labels.Append($"'{item["day_name"]}',");
//                values.Append($"{item["total_quantity"]},");
//            }

//            string l = labels.ToString().TrimEnd(',');
//            string v = values.ToString().TrimEnd(',');

//            string summaryBox = string.IsNullOrEmpty(summary) ? "" :
//                $"<div class='alert alert-info'><i class='bi bi-info-circle'></i> {summary}</div>";

//            string script = $@"
//<div class='chart-container'>
//    <canvas id='edaChart'></canvas>
//</div>

//<script>
//    var ctx = document.getElementById('edaChart');
//    new Chart(ctx, {{
//        type: 'bar',
//        data: {{ 
//            labels: [{l}], 
//            datasets: [{{
//                label: 'إجمالي الكمية', 
//                data: [{v}], 
//                backgroundColor: '#1a237e',
//                borderColor: '#1a237e',
//                borderWidth: 1,
//                borderRadius: 5,
//                barPercentage: 0.6
//            }}] 
//        }},
//        options: {{ 
//            responsive: true, 
//            maintainAspectRatio: false,
//            plugins: {{
//                legend: {{ display: true, position: 'top' }}
//            }},
//            scales: {{ 
//                y: {{ 
//                    beginAtZero: true,
//                    grid: {{ color: '#e9ecef' }},
//                    ticks: {{ font: {{ family: 'Segoe UI' }} }}
//                }},
//                x: {{
//                    grid: {{ display: false }},
//                    ticks: {{ font: {{ family: 'Segoe UI' }} }}
//                }}
//            }} 
//        }} 
//    }});
//</script>";

//            return HtmlBase.GenerateBaseHtml(title, script, summaryBox);
//        }
    }
}