using System;
using System.Text;
using Newtonsoft.Json.Linq;
using PharmacyFrontend.Helpers.Core;
using PharmacyFrontend.Helpers.Reports.ForecastParts; // استدعاء المجلد المعزل

namespace PharmacyFrontend.Helpers.Reports
{
    public static class ForecastReport
    {
        public static string Generate(string title, JToken data)
        {
            StringBuilder dates = new StringBuilder();
            StringBuilder pred = new StringBuilder();
            StringBuilder low = new StringBuilder();
            StringBuilder up = new StringBuilder();

            double totalPred = 0;
            double totalUp = 0;
            double totalLow = 0;

            // منطق معالجة البيانات واستخراج المجاميع
            foreach (var item in data)
            {
                dates.Append($"'{item["date"]}',");
                pred.Append($"{item["predicted"]},");
                low.Append($"{item["lower"]},");
                up.Append($"{item["upper"]},");

                totalPred += Convert.ToDouble(item["predicted"]);
                totalUp += Convert.ToDouble(item["upper"]);
                totalLow += Convert.ToDouble(item["lower"]);
            }

            string d = dates.ToString().TrimEnd(',');
            string p = pred.ToString().TrimEnd(',');
            string l = low.ToString().TrimEnd(',');
            string u = up.ToString().TrimEnd(',');

            // استدعاء ملفات العرض لتوليد HTML
            string summaryBox = ForecastKpiHtml.Generate(totalPred, totalUp, totalLow);
            string script = ForecastChartsHtml.Generate(d, p, l, u, totalPred, totalUp, totalLow);

            return HtmlBase.GenerateBaseHtml(title, script, summaryBox);
        }
    }
}