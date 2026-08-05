using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using system_optemos.AI.Helpers;
// هذا الكلاس مسؤول عن معالجة البيانات الخام من ال API، تطبيق الفلترة والفرز، وتوليد HTML لعرض تقرير تحليل مخاطر العملاء.
namespace system_optemos.AI.Forms.Services
{

    public static class CreditReportService
    {
        /*
         يأخذ البيانات الخام من قاعدة البيانات أو API
يفلتر البيانات حسب معايير المستخدم
يرتب النتائج حسب التفضيلات
يعيد النتائج المعدلة لعرضها في الواجهة  
         */
        public static JArray FilterAndSortData(JArray rawData, string filterText, string sortText)
        {
            //  الفلترة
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

            //  الترتيب
            if (sortText == "الأعلى ديناً")
            {
                // ترتيب تنازلي حسب الدين الحالي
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


        //public static string GenerateHtml(JArray data)
        //{
        //    // يمكنك استخدام HtmlGenerator إذا كان التنسيق بسيطاً، أو توليد HTML مخصص كما في GenerateAdvancedHtml
        //    return HtmlGenerator.GetCreditAnalysisHtml("تقرير تحليل مخاطر العملاء", data);
        //}

        // أو توليد HTML مخصص إذا أردت
        public static string GenerateAdvancedHtml(JArray data)
        {
            /*
             يحسب مستوى المخاطرة لكل عميل (عالي، متوسط، موثوق)
            ويحسب إجمالي الدين لجميع العملاء. 
            ثم 
            يبني صفوف الجدول بناءً على هذه البيانات ويضعها في قالب
            HTML لعرض تقرير شامل وجذاب
            هذا يسمح بعرض المعلومات بشكل أكثر تخصيصاً وتحكماً في التصميم.
             */
            int highRisk = data.Count(x => x["risk_details"]?["level"]?.ToString().Contains("High") == true);
            int moderateRisk = data.Count(x => x["risk_details"]?["level"]?.ToString().Contains("Moderate") == true);
            int reliable = data.Count(x => x["risk_details"]?["level"]?.ToString().Contains("Reliable") == true);
            double totalDebt = data.Sum(x => x["current_debt"]?.Value<double>() ?? 0);

            StringBuilder tableRows = BuildTableRows(data);

            return BuildHtmlDocument(highRisk, moderateRisk, reliable, totalDebt, tableRows.ToString());
        }

        //  لبناء صفوف الجدول بناءً على بيانات العملاء
        private static StringBuilder BuildTableRows(JArray data)
        {
            // بناء صفوف الجدول هنا لتمريرها لاحقاً
            StringBuilder tableRows = new StringBuilder();
            foreach (var item in data)
            {
                string name = item["customer_name"]?.ToString() ?? "غير معروف";
                double debt = item["current_debt"]?.Value<double>() ?? 0;
                string score = item["risk_score"]?.ToString() ?? "0.00";
                // تحويل درجة المخاطرة إلى قيمة عشرية
                double scoreVal = double.Parse(score);
                var riskDetails = item["risk_details"] as JObject;
                string level = riskDetails?["level"]?.ToString() ?? "Unknown";
                string color = riskDetails?["color"]?.ToString() ?? "#999";
                int invoiceCount = item["invoice_count"]?.Value<int>() ?? 0;
                double avgAge = item["avg_invoice_age"]?.Value<double>() ?? 0;
                // بناء شريط التقدم لدرجة المخاطرة
                string progressBar = $@"
                    <div style='width:100%; background:#e0e0e0; border-radius:10px; height:20px;'>
                        <div style='width:{scoreVal * 100}%; background:{color}; height:100%; 
                                    border-radius:10px; transition:width 0.5s;'></div>
                    </div>";
                /*
                 | الرمز | المعنى                                     |
| ----- | ------------------------------------------ |
| `$`   | يسمح بإدراج متغيرات داخل النص `{variable}` |
| `@`   | يحافظ على تنسيق النص متعدد الأسطر كما هو   |

                 */

                // بناء صف الجدول لكل عميل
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
        /*
         display: flex: يُنظم البطاقات في صف أفقي
gap: 20px: مسافة 20 بكسل بين البطاقات
flex-wrap: wrap: يسمح للبطاقات بالالتفاف في صفوف متعددة على الشاشات الصغيرة
         */
        // بناء المستند HTML الكامل باستخدام القالب والبيانات المحسوبة

        /*
         <canvas> هو عنصر HTML5 يُستخدم لرسم الرسوم البيانية والرسومات باستخدام JavaScript
id='riskChart' هو معرف فريد يُستخدم للإشارة إلى هذا العنصر في الكود
         */

        /*
         getElementById('riskChart') - يبحث عن عنصر <canvas> بمعرف riskChart
.getContext('2d') - يحصل على سياق الرسم ثنائي الأبعاد
const ctx - يُخزن السياق في متغير ctx لاستخدامه لاحقاً
         */

        //doughnut = رسم بياني دائري مع ثقب في المنتصف
        private static string BuildHtmlDocument(int highRisk, int moderateRisk, int reliable, double totalDebt, string tableRows)
        {
            return $@"
<!DOCTYPE html>
<html dir='rtl'>
<head>
    <meta charset='utf-8'>
    <title> تقـــريــر مخـــاطـــر تســــديدات العــمــــلاء </title>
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
           
            تقرير تحليل مخاطر تسديدات العملاء
        </h1>
      

        <div class='kpi-container'>
            <div class='kpi-card'>
                <div class='kpi-label'>العملاء المعرضون</div>
                <div class='kpi-value' style='color: #f44336;'>{highRisk}</div>
                <div style='color: #f44336; font-size: 12px;'>خطر عالي</div>
            </div>
            <div class='kpi-card'>
                <div class='kpi-label'> تحت المراقبة</div>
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
                <div style='color: #666; font-size: 12px;'>ريال يمني YER</div>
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
                        <th>درجة المخاطرة </th>
                        <th>الدين الحالي</th>
                        <th>عدد الفواتير</th>
                        <th>متوسط المدة الزمنية للفاتورة</th>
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
                    title: {{ display: true, text: 'مخطط توزيع مخاطر تسديدات العملاء', font: {{ size: 18 }} }}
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