using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports
{
    public static class ExpiryItemsSection
    {
        public static string Generate(JToken expiryData)
        {
            if (expiryData == null || !expiryData.HasValues) return "";

            StringBuilder rows = new StringBuilder();
            // ترتيب البيانات حسب الأيام المتبقية
            var sortedData = expiryData.OrderBy(item => item["days_left"].Value<int>());

            foreach (var item in sortedData)
            {
                string name = item["item_name"]?.ToString() ?? "غير معروف";
                string date = !string.IsNullOrEmpty(item["expiry_date"]?.ToString()) ? item["expiry_date"].ToString().Substring(0, 10) : "";
                int days = item["days_left"].Value<int>();

                string rowClass = days <= 7 ? "table-danger" : "table-warning";
                string badgeClass = days <= 7 ? "bg-danger" : "bg-warning text-dark";

                rows.Append($"<tr class='{rowClass}'>");
                rows.Append($"<td><strong>{name}</strong></td>");
                rows.Append($"<td>{item["quantity"]}</td>");
                rows.Append($"<td>{date}</td>");
                rows.Append($"<td class='fw-bold'>{days}</td>");
                rows.Append($"<td><span class='badge {badgeClass}'>{(days <= 7 ? "حرج 🔥" : "تحذير ⚠️")}</span></td>");
                rows.Append("</tr>");
            }

            return $@"
        <div id='section-expiry' class='report-section'>
            <div class='d-flex justify-content-between align-items-center mb-3'>
                <h4 class='text-danger mb-0'><i class='bi bi-calendar-x'></i> الأصناف المنتهية (مرتبة من الأعجل)</h4>
                <button class='btn btn-danger export-btn btn-sm' onclick=""prepareAndPrint('expiry')"">
                    <i class='bi bi-printer'></i> تصدير القسم
                </button>
            </div>
            <div class='table-responsive'>
                <table class='table table-hover prof-table'>
                    <thead class='table-danger'>
                        <tr>
                            <th>الدواء</th>
                            <th>الكمية</th>
                            <th>تاريخ الانتهاء</th>
                            <th>أيام متبقية</th>
                            <th>الحالة</th>
                        </tr>
                    </thead>
                    <tbody>{rows}</tbody>
                </table>
            </div>
        </div>";
        }
    }
}