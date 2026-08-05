//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace system_optemos.AI.Helpers.Reports.CreditParts
//{
//    public static class CreditTableHtml
//    {
//        public static string Generate(string tableRows)
//        {
//            return @"
//<div class='card shadow-sm'>
//    <div class='card-header bg-dark text-white'>
//        <h5 class='mb-0'><i class='bi bi-people'></i> تفاصيل العملاء</h5>
//    </div>
//    <div class='card-body p-0'>
//        <div class='table-responsive'>
//            <table class='table table-hover mb-0'>
//                <thead class='table-dark'>
//                    <tr>
//                        <th>العميل</th>
//                        <th class='text-center'>المستوى</th>
//                        <th class='text-center'>درجة المخاطرة</th>
//                        <th class='text-end'>الدين الحالي</th>
//                        <th class='text-center'>الفواتير</th>
//                        <th class='text-center'>متوسط العمر</th>
//                    </tr>
//                </thead>
//                <tbody>" + tableRows + @"</tbody>
//            </table>
//        </div>
//    </div>
//</div>";
//        }
//    }
//}