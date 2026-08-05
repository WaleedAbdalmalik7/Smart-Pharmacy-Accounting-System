//// يستخدم هذا النموذج لعرض معلومات الائتمان للعملاء في واجهة المستخدم. يحتوي على عدد العملاء في كل فئة من فئات المخاطر (عالي الخطورة، متوسط الخطورة، موثوقين) بالإضافة إلى مجموع الديون لجميع العملاء. كما يحتوي على نصوص الفلترة والفرز الحالية لعرض المعلومات بشكل مناسب في الواجهة.
//namespace system_optemos.AI.Forms.Models
//{
//    public class CreditViewModel
//    {
//        public int HighRiskCount { get; set; }  // عدد العملاء عاليي الخطورة
//        public int ModerateRiskCount { get; set; } // عدد العملاء متوسطي الخطورة
//        public int ReliableCount { get; set; } // عدد العملاء الموثوقين
//        public double TotalDebt { get; set; } //عرض مجموع الديون لجميع العملاء
//        public string FilterText { get; set; } // نص الفلترة الحالي
//        public string SortText { get; set; }  // نص الفرز الحالي
//    }
//}