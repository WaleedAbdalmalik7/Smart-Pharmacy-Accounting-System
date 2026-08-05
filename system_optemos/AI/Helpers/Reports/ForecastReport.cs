using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using system_optemos.AI.Helpers.Core;
using system_optemos.AI.Helpers.Reports.ForecastParts;

namespace system_optemos.AI.Helpers.Reports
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