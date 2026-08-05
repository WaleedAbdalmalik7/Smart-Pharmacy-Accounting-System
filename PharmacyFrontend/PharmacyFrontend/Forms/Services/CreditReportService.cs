using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Text;
using PharmacyFrontend.Helpers;

namespace PharmacyFrontend.Forms.Services
{

    public static class CreditReportService
    {
        public static JArray FilterAndSortData(JArray rawData, string filterText, string sortText)
        {
            // 1. التصفية
            JArray filteredData = new JArray();
            foreach (JObject item in rawData)
            {
                string level = item["risk_details"]?["level"]?.ToString() ?? "";
                bool include = filterText == "الكل" ||
                   (filterText == "موثوق" && level.Contains("Reliable")) ||
                   (filterText == "تحذير" && level.Contains("Moderate")) ||
                   (filterText == "عالي المخاطرة" && level.Contains("High"));

                if (include) filteredData.Add(item);
            }

            // 2. الترتيب
            if (sortText == "الأعلى ديناً")
            {
                filteredData = new JArray(filteredData.OrderByDescending(x => x["current_debt"]));
            }
            else if (sortText == "الأعلى مخاطرة")
            {
                filteredData = new JArray(filteredData.OrderByDescending(x => x["risk_score"]));
            }
            else if (sortText == "عدد الفواتير")
            {
                filteredData = new JArray(filteredData.OrderByDescending(x => x["invoice_count"]));
            }

            return filteredData;
        }

        public static string GenerateHtml(JArray data)
        {
            // استخدام HtmlGenerator الموجود مسبقاً!
            return HtmlGenerator.GetCreditAnalysisHtml("تقرير تحليل مخاطر الائتمان", data);
        }

        // أو توليد HTML مخصص إذا أردت
        public static string GenerateAdvancedHtml(JArray data)
        {
            int highRisk = data.Count(x => x["risk_details"]?["level"]?.ToString().Contains("High") == true);
            int moderateRisk = data.Count(x => x["risk_details"]?["level"]?.ToString().Contains("Moderate") == true);
            int reliable = data.Count(x => x["risk_details"]?["level"]?.ToString().Contains("Reliable") == true);
            double totalDebt = data.Sum(x => x["current_debt"]?.Value<double>() ?? 0);

            StringBuilder tableRows = BuildTableRows(data);

            return BuildHtmlDocument(highRisk, moderateRisk, reliable, totalDebt, tableRows.ToString());
        }

        private static StringBuilder BuildTableRows(JArray data)
        {
            StringBuilder tableRows = new StringBuilder();
            foreach (var item in data)
            {
                string name = item["customer_name"]?.ToString() ?? "غير معروف";
                double debt = item["current_debt"]?.Value<double>() ?? 0;
                string score = item["risk_score"]?.ToString() ?? "0.00";
                double scoreVal = double.Parse(score);
                var riskDetails = item["risk_details"] as JObject;
                string level = riskDetails?["level"]?.ToString() ?? "Unknown";
                string color = riskDetails?["color"]?.ToString() ?? "#999";
                int invoiceCount = item["invoice_count"]?.Value<int>() ?? 0;
                double avgAge = item["avg_invoice_age"]?.Value<double>() ?? 0;

                string progressBar = $@"
                    <div style='width:100%; background:#e0e0e0; border-radius:10px; height:20px;'>
                        <div style='width:{scoreVal * 100}%; background:{color}; height:100%; 
                                    border-radius:10px; transition:width 0.5s;'></div>
                    </div>";

                tableRows.Append($@"
                    <tr style='border-bottom:1px solid #eee;'>
                        <td style='padding:15px; font-weight:bold;'>{name}</td>
                        <td style='padding:15px; text-align:center;'>
                            <span style='background:{color}; color:white; padding:5px 15px; 
                                         border-radius:20px; font-size:12px; font-weight:bold;'>{level}</span>
                        </td>
                        <td style='padding:15px; text-align:center; direction:ltr;'>
                            <div style='font-size:20px; font-weight:bold; color:{color};'>{scoreVal * 100:0}%</div>
                            {progressBar}
                        </td>
                        <td style='padding:15px; text-align:center; font-family:monospace;'>{debt:N0}</td>
                        <td style='padding:15px; text-align:center;'>{invoiceCount}</td>
                        <td style='padding:15px; text-align:center;'>{avgAge:N0} يوم</td>
                    </tr>");
            }
            return tableRows;
        }

        private static string BuildHtmlDocument(int highRisk, int moderateRisk, int reliable, double totalDebt, string tableRows)
        {
            return $@"
<!DOCTYPE html>
<html dir='rtl'>
<head>
    <meta charset='utf-8'>
    <title>تقرير XGBoost للائتمان</title>
    <script src='https://cdn.jsdelivr.net/npm/chart.js'></script>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, sans-serif; margin: 0; padding: 20px; background: #f5f5f5; }}
        .container {{ max-width: 1400px; margin: 0 auto; }}
        .kpi-container {{ display: flex; gap: 20px; margin-bottom: 30px; flex-wrap: wrap; }}
        .kpi-card {{ flex: 1; min-width: 200px; background: white; padding: 20px; border-radius: 15px; box-shadow: 0 4px 15px rgba(0,0,0,0.1); text-align: center; transition: transform 0.3s; }}
        .kpi-card:hover {{ transform: translateY(-5px); }}
        .kpi-value {{ font-size: 36px; font-weight: bold; margin: 10px 0; }}
        .kpi-label {{ color: #666; font-size: 14px; }}
        .chart-container {{ background: white; padding: 30px; border-radius: 15px; margin-bottom: 30px; box-shadow: 0 4px 15px rgba(0,0,0,0.1); height: 400px; }}
        .table-container {{ background: white; padding: 30px; border-radius: 15px; box-shadow: 0 4px 15px rgba(0,0,0,0.1); }}
        table {{ width: 100%; border-collapse: collapse; }}
        th {{ background: linear-gradient(135deg, #1a237e, #3949ab); color: white; padding: 15px; text-align: center; font-weight: 600; }}
        tr:hover {{ background: #f5f5f5; }}
        .ai-badge {{ display: inline-block; background: linear-gradient(90deg, #00c853, #64dd17); color: white; padding: 5px 15px; border-radius: 20px; font-size: 12px; font-weight: bold; margin-right: 10px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h1 style='color: #1a237e; margin-bottom: 10px;'>
            <span class='ai-badge'>🤖 XGBoost AI</span>
            تقرير تحليل مخاطر تسديدات العملاء
        </h1>
      

        <div class='kpi-container'>
            <div class='kpi-card'>
                <div class='kpi-label'>العملاء المعرضون</div>
                <div class='kpi-value' style='color: #f44336;'>{highRisk}</div>
                <div style='color: #f44336; font-size: 12px;'>خطر عالي</div>
            </div>
            <div class='kpi-card'>
                <div class='kpi-label'>تحت المراقبة</div>
                <div class='kpi-value' style='color: #ff9800;'>{moderateRisk}</div>
                <div style='color: #ff9800; font-size: 12px;'>تنبيه</div>
            </div>
            <div class='kpi-card'>
                <div class='kpi-label'>العملاء الموثوقون</div>
                <div class='kpi-value' style='color: #4caf50;'>{reliable}</div>
                <div style='color: #4caf50; font-size: 12px;'>آمن</div>
            </div>
            <div class='kpi-card'>
                <div class='kpi-label'>إجمالي المديونية</div>
                <div class='kpi-value' style='color: #1a237e;'>{totalDebt:N0}</div>
                <div style='color: #666; font-size: 12px;'>ريال</div>
            </div>
        </div>

        <div class='chart-container'>
            <canvas id='riskChart'></canvas>
        </div>

        <div class='table-container'>
            <h3 style='color: #1a237e; margin-bottom: 20px;'>📋 تفاصيل مخاطر تسديدات العملاء</h3>
            <table>
                <thead>
                    <tr>
                        <th>العميل</th>
                        <th>المستوى</th>
                        <th>درجة المخاطرة (XGBoost)</th>
                        <th>الدين الحالي</th>
                        <th>عدد الفواتير</th>
                        <th>متوسط عمر الفاتورة</th>
                    </tr>
                </thead>
                <tbody>{tableRows}</tbody>
            </table>
        </div>
    </div>

    <script>
        const ctx = document.getElementById('riskChart').getContext('2d');
        new Chart(ctx, {{
            type: 'doughnut',
            data: {{
                labels: ['خطر عالي', 'تنبيه', 'موثوق'],
                datasets: [{{
                    data: [{highRisk}, {moderateRisk}, {reliable}],
                    backgroundColor: ['#f44336', '#ff9800', '#4caf50'],
                    borderWidth: 0
                }}]
            }},
            options: {{
                responsive: true,
                maintainAspectRatio: false,
                plugins: {{
                    legend: {{ position: 'right', labels: {{ font: {{ size: 14 }}, padding: 20 }} }},
                    title: {{ display: true, text: 'توزيع مخاطر العملاء - نموذج XGBoost', font: {{ size: 18 }} }}
                }},
                cutout: '60%'
            }}
        }});
    </script>
</body>
</html>";
        }
    }
}