using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports.StockoutParts
{

    public static class StockoutTableHtml
    {
        public static string Generate(string tableRows, int totalItems)
        {
            return @"
<div class='table-responsive'>
    <table class='table table-hover align-middle prof-table'>
        <thead class='table-primary'>
            <tr>
                <th><i class='bi bi-capsule'></i> اسم الدواء</th>
                <th><i class='bi bi-folder'></i> الفئة</th>
                <th><i class='bi bi-box-seam'></i> المخزون</th>
                <th><i class='bi bi-clock-history'></i> أيام النفاد</th>
                <th><i class='bi bi-exclamation-triangle'></i> حالة الصنف</th>
                <th><i class='bi bi-lightbulb'></i> التوصية</th>
            </tr>
        </thead>
        <tbody class='table-group-divider'>
            " + tableRows + @"
        </tbody>
    </table>
</div>

<div class='d-flex justify-content-between align-items-center mt-3'>
    <span class='text-muted'><i class='bi bi-list-ol'></i> إجمالي: " + totalItems + @" صنف</span>
    <button onclick='window.print()' class='btn btn-primary'>
        <i class='bi bi-printer'></i> طباعة
    </button>
</div>";
        }
    }
}