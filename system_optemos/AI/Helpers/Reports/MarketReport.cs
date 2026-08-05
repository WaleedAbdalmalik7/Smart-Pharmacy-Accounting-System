using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using system_optemos.AI.Helpers.Core;
using system_optemos.AI.Helpers.Reports.MarketParts;

namespace system_optemos.AI.Helpers.Reports
{

    public static class MarketReport
    {
        public static string Generate(string title, JToken data)
        {
         
            if (data == null || !data.HasValues)
            {
                return HtmlBase.GenerateStandaloneHtml(title,
                    "<div class='alert alert-warning text-center'><i class='bi bi-exclamation-triangle'></i> لا توجد بيانات للتحليل السوقي.</div>");
            }

            StringBuilder labels = new StringBuilder();
            StringBuilder soldValues = new StringBuilder();

            //  
            foreach (var item in data)
            {
                string name = "";
                double value = 0;

                if (item["item_name_arabic"] != null)
                {
                    name = item["item_name_arabic"].ToString();
                    value = item["total_sold"] != null ? Convert.ToDouble(item["total_sold"]) : 0;
                }
                else if (item["category_name_arabic"] != null)
                {
                    name = item["category_name_arabic"].ToString();
                    value = item["cat_total_sold"] != null ? Convert.ToDouble(item["cat_total_sold"]) : 0;
                }
                else
                {
                    continue;
                }

                labels.Append("'" + name.Replace("'", "\\'") + "',");
                soldValues.Append(value + ",");
            }

            string l = labels.ToString().TrimEnd(',');
            string s = soldValues.ToString().TrimEnd(',');

         
            if (string.IsNullOrEmpty(l) || string.IsNullOrEmpty(s))
            {
                return HtmlBase.GenerateStandaloneHtml(title,
                    "<div class='alert alert-danger text-center'><i class='bi bi-x-circle'></i> فشل تحميل البيانات: القيم فارغة.</div>");
            }

      
            string content = MarketChartsHtml.Generate(l, s);

            return HtmlBase.GenerateStandaloneHtml(title, content);
        }
    }
}