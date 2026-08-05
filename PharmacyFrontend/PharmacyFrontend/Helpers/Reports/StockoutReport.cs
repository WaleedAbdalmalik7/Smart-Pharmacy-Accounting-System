using System.Text;
using Newtonsoft.Json.Linq;
using PharmacyFrontend.Helpers.Core;
using PharmacyFrontend.Helpers.Reports.StockoutParts; // استدعاء المجلد المعزل

namespace PharmacyFrontend.Helpers.Reports
{

    public static class StockoutReport
    {
        public static string Generate(string title, JToken data)
        {
            if (!data.HasValues)
            {
                return HtmlBase.GenerateBaseHtml(title,
                    "<div class='alert alert-info text-center'><i class='bi bi-info-circle'></i> لا توجد بيانات مطابقة للبحث.</div>");
            }

            // منطق الحسابات وتحديد الأنماط (Logic)
            int criticalCount = 0;
            int warningCount = 0;
            int safeCount = 0;
            StringBuilder tableRows = new StringBuilder();

            foreach (var item in data)
            {
                string status = item["status"]?.ToString() ?? "";
                string color = item["color"]?.ToString() ?? "#999";
                int daysOut = item["days_out"] != null ? item["days_out"].Value<int>() : 0;

                // تحديد الفئات والألوان
                string badgeClass = "secondary";
                string statusIcon = "";
                string rowClass = "";

                if (color == "#f44336" || daysOut <= 7)
                {
                    badgeClass = "danger";
                    statusIcon = "🔴";
                    rowClass = "table-danger";
                    criticalCount++;
                }
                else if (color == "#ff9800" || daysOut <= 30)
                {
                    badgeClass = "warning";
                    statusIcon = "🟡";
                    rowClass = "table-warning";
                    warningCount++;
                }
                else
                {
                    badgeClass = "success";
                    statusIcon = "🟢";
                    rowClass = "table-success";
                    safeCount++;
                }

                // بناء صفوف الجدول
                tableRows.Append("<tr class='" + rowClass + "'>");
                tableRows.Append("<td><strong>" + item["item_name"] + "</strong></td>");
                tableRows.Append("<td><span class='badge bg-light text-dark border'>" + item["category"] + "</span></td>");
                tableRows.Append("<td><span class='fs-5 fw-bold text-primary'>" + item["stock"] + "</span></td>");
                tableRows.Append("<td><span class='badge bg-" + badgeClass + " fs-6'>" + statusIcon + " " + item["days_out"] + " يوم</span></td>");
                tableRows.Append("<td><span class='badge bg-" + badgeClass + "'>" + statusIcon + " " + status + "</span></td>");
                tableRows.Append("<td><small class='text-muted'><i class='bi bi-lightbulb'></i> " + item["recommendation"] + "</small></td>");
                tableRows.Append("</tr>");
            }

            // استدعاء ملفات العرض
            string kpiCards = StockoutKpiHtml.Generate(criticalCount, warningCount, safeCount);
            string tableSection = StockoutTableHtml.Generate(tableRows.ToString(), criticalCount + warningCount + safeCount);

            return HtmlBase.GenerateBaseHtml(title, kpiCards + tableSection);
        }
    }
}