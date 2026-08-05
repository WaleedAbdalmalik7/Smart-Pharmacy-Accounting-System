using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using system_optemos.AI.Helpers.Financial;
using system_optemos.AI.Helpers.Reports;

namespace system_optemos.AI.Helpers
{

    public static class HtmlGenerator
    {
        // ✅ جميع الدوال العامة محفوظة بنفس الاسم والتوقيع للتوافق مع الملفات الأخرى

        public static string GetStockoutDashboardHtml(string title, JToken data) =>
            StockoutReport.Generate(title, data);

        public static string GetForecastHtml(string title, JToken data) =>
            ForecastReport.Generate(title, data);

        //public static string GetEDAHtml(string title, JToken data, string summary = "") =>
        //    EDAReport.Generate(title, data, summary);

        public static string GetExpiryHtml(string title, JToken expiryData, JToken lossData = null) =>
            ExpiryReport.Generate(title, expiryData, lossData);

        public static string GetFinancialLossHtml(JToken lossData) =>
            FinancialLossReport.Generate(lossData);

        public static string GetMarketAnalysisHtml(string title, JToken data) =>
            MarketReport.Generate(title, data);
        public static string GetEDAHtmlCombined(string title, JToken dailyData, JToken monthlyData, string summary = "") =>
             EDAReport.GenerateCombinedReport(title, dailyData, monthlyData, summary);
        //public static string GetCreditAnalysisHtml(string title, JToken data) =>
        //    CreditReport.Generate(title, data);
    }
}