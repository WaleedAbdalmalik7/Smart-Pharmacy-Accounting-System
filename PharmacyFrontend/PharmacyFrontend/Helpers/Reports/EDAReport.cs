//using System.Text;
//using Newtonsoft.Json.Linq;
//using PharmacyFrontend.Helpers.Core;

//namespace PharmacyFrontend.Helpers.Reports
//{
//    public static class EDAReport
//    {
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

//            string script = $@"
//<script>
//    var container = document.createElement('div');
//    container.className = 'chart-container';
//    document.currentScript.parentElement.appendChild(container);

//    var ctx = document.createElement('canvas');
//    container.appendChild(ctx);

//    new Chart(ctx, {{
//        type: 'bar',
//        data: {{ labels: [{l}], datasets: [{{ label: 'إجمالي الكمية', data: [{v}], backgroundColor: '#1a237e', borderRadius: 5 }}] }},
//        options: {{ responsive: true, maintainAspectRatio: false, scales: {{ y: {{ beginAtZero: true, grid: {{color: '#e0e0e0'}} }} }} }}
//    }});
//</script>";

//            string summaryBox = string.IsNullOrEmpty(summary) ? "" : $"<div class='summary-box'>{summary}</div>";
//            return HtmlBase.GenerateBaseHtml(title, script, summaryBox);
//        }
//    }
//}

using System.Text;
using Newtonsoft.Json.Linq;
using PharmacyFrontend.Helpers.Core;

namespace PharmacyFrontend.Helpers.Reports
{

    public static class EDAReport
    {
        public static string Generate(string title, JToken data, string summary = "")
        {
            StringBuilder labels = new StringBuilder();
            StringBuilder values = new StringBuilder();

            foreach (var item in data)
            {
                labels.Append($"'{item["day_name"]}',");
                values.Append($"{item["total_quantity"]},");
            }

            string l = labels.ToString().TrimEnd(',');
            string v = values.ToString().TrimEnd(',');

            string summaryBox = string.IsNullOrEmpty(summary) ? "" :
                $"<div class='alert alert-info'><i class='bi bi-info-circle'></i> {summary}</div>";

            string script = $@"
<div class='chart-container'>
    <canvas id='edaChart'></canvas>
</div>

<script>
    var ctx = document.getElementById('edaChart');
    new Chart(ctx, {{
        type: 'bar',
        data: {{ 
            labels: [{l}], 
            datasets: [{{
                label: 'إجمالي الكمية', 
                data: [{v}], 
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
</script>";

            return HtmlBase.GenerateBaseHtml(title, script, summaryBox);
        }
    }
}