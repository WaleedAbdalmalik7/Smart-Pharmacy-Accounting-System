namespace PharmacyFrontend.Forms.Models
{
    public class CreditViewModel
    {
        public int HighRiskCount { get; set; }
        public int ModerateRiskCount { get; set; }
        public int ReliableCount { get; set; }
        public double TotalDebt { get; set; }
        public string FilterText { get; set; }
        public string SortText { get; set; }
    }
}