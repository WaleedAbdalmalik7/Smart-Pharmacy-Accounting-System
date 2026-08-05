using Newtonsoft.Json.Linq;
using PharmacyFrontend.Helpers.Financial;
using PharmacyFrontend.Helpers.Reports;

namespace PharmacyFrontend.Helpers
{

    public static class HtmlGenerator
    {
        // ✅ جميع الدوال العامة محفوظة بنفس الاسم والتوقيع للتوافق مع الملفات الأخرى

        public static string GetStockoutDashboardHtml(string title, JToken data) =>
            StockoutReport.Generate(title, data);

        public static string GetForecastHtml(string title, JToken data) =>
            ForecastReport.Generate(title, data);

        public static string GetEDAHtml(string title, JToken data, string summary = "") =>
            EDAReport.Generate(title, data, summary);

        public static string GetExpiryHtml(string title, JToken expiryData, JToken lossData = null) =>
            ExpiryReport.Generate(title, expiryData, lossData);

        public static string GetFinancialLossHtml(JToken lossData) =>
            FinancialLossReport.Generate(lossData);

        public static string GetMarketAnalysisHtml(string title, JToken data) =>
            MarketReport.Generate(title, data);

        public static string GetCreditAnalysisHtml(string title, JToken data) =>
            CreditReport.Generate(title, data);
    }
}