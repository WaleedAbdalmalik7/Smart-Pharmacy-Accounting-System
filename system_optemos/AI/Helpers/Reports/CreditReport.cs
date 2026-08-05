//using Newtonsoft.Json.Linq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using system_optemos.AI.Helpers.Core;
//using system_optemos.AI.Helpers.Reports.CreditParts;

//namespace system_optemos.AI.Helpers.Reports


//{ 
//    public static class CreditReport
//{
//    public static string Generate(string title, JToken data)
//    {
//        // التحقق من وجود البيانات
//        if (data == null || !data.HasValues)
//        {
//            return HtmlBase.GenerateStandaloneHtml(title,
//                "<div class='alert alert-warning text-center'><i class='bi bi-exclamation-circle'></i> لا توجد بيانات للعملاء.</div>");
//        }

//        // منطق المعالجة والحسابات (يظل في الملف الرئيسي ليتحكم بالبيانات)
//        int highRisk = 0, moderateRisk = 0, reliable = 0;
//        double totalDebt = 0;
//        StringBuilder tableRows = new StringBuilder();

//        foreach (var item in data)
//        {
//            string name = item["customer_name"] != null ? item["customer_name"].ToString() : "غير معروف";
//            double debt = item["current_debt"] != null ? item["current_debt"].Value<double>() : 0;
//            string score = item["risk_score"] != null ? item["risk_score"].ToString() : "0.00";
//            double scoreVal = double.Parse(score);
//            var riskDetails = item["risk_details"] as JObject;
//            string level = riskDetails != null && riskDetails["level"] != null ? riskDetails["level"].ToString() : "Unknown";
//            int invoiceCount = item["invoice_count"] != null ? item["invoice_count"].Value<int>() : 0;
//            double avgAge = item["avg_invoice_age"] != null ? item["avg_invoice_age"].Value<double>() : 0;

//            totalDebt += debt;
//            if (level.Contains("High")) highRisk++;
//            else if (level.Contains("Moderate")) moderateRisk++;
//            else reliable++;

//            string badgeClass = level.Contains("High") ? "danger" : (level.Contains("Moderate") ? "warning" : "success");

//            // بناء صفوف الجدول هنا لتمريرها لاحقاً
//            tableRows.Append(@"
//                    <tr>
//                        <td class='fw-bold'>" + name + @"</td>
//                        <td class='text-center'>
//                            <span class='badge bg-" + badgeClass + @"'>" + level + @"</span>
//                        </td>
//                        <td class='text-center'>
//                            <div class='fw-bold text-" + badgeClass + @"'>" + (scoreVal * 100).ToString("0") + @"%</div>
//                            <div class='progress' style='height: 8px;'>
//                                <div class='progress-bar bg-" + badgeClass + @"' role='progressbar' style='width: " + (scoreVal * 100) + @"%;' 
//                                     aria-valuenow='" + (scoreVal * 100) + @"' aria-valuemin='0' aria-valuemax='100'></div>
//                            </div>
//                        </td>
//                        <td class='text-end font-monospace'>" + debt.ToString("N0") + @"</td>
//                        <td class='text-center'>" + invoiceCount + @"</td>
//                        <td class='text-center'>" + avgAge.ToString("F1") + @" يوم</td>
//                    </tr>");
//        }

//        // تجميع المحتوى من الملفات الفرعية
//        string kpiSection = CreditKpiHtml.Generate(highRisk, moderateRisk, reliable, totalDebt);
//        string chartSection = CreditChartHtml.Generate(highRisk, moderateRisk, reliable);
//        string tableSection = CreditTableHtml.Generate(tableRows.ToString());

//        string fullContent = $@"
//{kpiSection}
//{chartSection}
//{tableSection}";

//        return HtmlBase.GenerateStandaloneHtml(title, fullContent);
//    }
//}
//}