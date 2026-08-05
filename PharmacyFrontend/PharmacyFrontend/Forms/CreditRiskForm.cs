using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json.Linq;
using PharmacyFrontend.Forms.Helpers;
using PharmacyFrontend.Forms.Services;
using PharmacyFrontend.Helpers;
using PharmacyFrontend.Services;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyFrontend.Forms
{
    public partial class CreditRiskForm : Form
    {
        private readonly ApiService _apiService = new ApiService();

        public CreditRiskForm()
        {
            InitializeComponent();

            // تطبيق الألوان والتعديلات الأولية
            ApplyThemeColors();

            // تعيين القيم الافتراضية للقوائم (لمنع القوائم الفارغة)
            SetComboBoxDefaults();

            InitializeAsync();
        }

        private void ApplyThemeColors()
        {
            // الألوان المستندة إلى الـ JSON المرسل
            Color primaryColor = Color.FromArgb(6, 0, 139); // Primary Text / Header
            Color buttonBgColor = Color.FromArgb(253, 253, 253); // Button Color

            panelHeader.BackColor = primaryColor;

            // تطبيق اللون الفاتح على زر التصدير
            btnExport.BackColor = buttonBgColor;
            btnExport.ForeColor = primaryColor;
        }

        private void SetComboBoxDefaults()
        {
            if (cmbFilter.Items.Count > 0) cmbFilter.SelectedIndex = 0; // "الكل"
            if (cmbSort.Items.Count > 0) cmbSort.SelectedIndex = 0;   // "الأعلى ديناً"
        }

        private async void InitializeAsync()
        {
            await webView.EnsureCoreWebView2Async(null);

            // حقن كود JavaScript لتنظيم الإشعارات (Toast) لضمان عملها دائماً
            // هذا يجعل الرسائل جذابة وغير مُجمّدة للنظام
            await webView.CoreWebView2.ExecuteScriptAsync(@"
                window.showToast = function(msg, type) {
                    // إنشاء عنصر الإشعار
                    var toast = document.createElement('div');
                    toast.style.position = 'fixed';
                    toast.style.top = '20px';
                    toast.style.left = '50%';
                    toast.style.transform = 'translateX(-50%)';
                    toast.style.zIndex = '99999';
                    toast.style.padding = '12px 24px';
                    toast.style.borderRadius = '8px';
                    toast.style.boxShadow = '0 4px 12px rgba(0,0,0,0.15)';
                    toast.style.fontFamily = 'Segoe UI';
                    toast.style.fontSize = '14px';
                    toast.style.display = 'flex';
                    toast.style.alignItems = 'center';
                    toast.style.minWidth = '300px';
                    toast.style.opacity = '0';
                    toast.style.transition = 'all 0.3s ease';
                    
                    var color = '#333';
                    var icon = 'ℹ️';
                    if(type === 'success') { color = '#198754'; icon = '✅'; }
                    if(type === 'error') { color = '#dc3545'; icon = '❌'; }
                    if(type === 'warning') { color = '#ffc107'; icon = '⚠️'; }
                    
                    toast.style.backgroundColor = '#fff';
                    toast.style.borderRight = '5px solid ' + color;
                    toast.style.color = '#333';
                    
                    toast.innerHTML = '<span style=""margin-left:10px; font-size:18px;"">' + icon + '</span> <span>' + msg + '</span>';
                    
                    // زر الإغلاق
                    var closeBtn = document.createElement('span');
                    closeBtn.innerHTML = '&times;';
                    closeBtn.style.marginRight = 'auto';
                    closeBtn.style.cursor = 'pointer';
                    closeBtn.style.fontSize = '20px';
                    closeBtn.onclick = function() { 
                        toast.style.opacity = '0';
                        setTimeout(function(){ if(toast.parentNode) document.body.removeChild(toast); }, 300);
                    };
                    toast.appendChild(closeBtn);
                    
                    document.body.appendChild(toast);
                    
                    // الأنيميشن للظهور
                    setTimeout(function(){ toast.style.opacity = '1'; toast.style.top = '30px'; }, 10);
                    
                    // إخفاء تلقائي
                    setTimeout(function() {
                        toast.style.opacity = '0';
                        setTimeout(function(){ if(toast.parentNode) document.body.removeChild(toast); }, 300);
                    }, 4000);
                };
            ");

            await LoadCreditAnalysisAsync();
        }

        private async Task LoadCreditAnalysisAsync()
        {
            try
            {
                // استخدام الإشعار الجذاب بدلاً من تجميد الواجهة
                ShowToast("🔄 جاري الاتصال بنموذج XGBoost...", "info");

                // ملاحظة: تم إزالة UIHelper.SetLoading لضمان عدم تجميد النظام كما طلبت

                var result = await _apiService.GetDataAsync("/analytics/customer-credit-analysis");

                if (result["error"] != null)
                {
                    ShowToast($"❌ خطأ: {result["error"]}", "error");
                    return;
                }

                var rawData = result["data"] as JArray;

                if (rawData == null || !rawData.HasValues)
                {
                    ShowToast("⚠️ لا توجد بيانات عملاء", "warning");
                    ShowNoDataMessage();
                    return;
                }

                ShowToast($"✅ تم استلام {rawData.Count} عميل - جاري التحليل...", "info");

                string filterText = cmbFilter.SelectedItem?.ToString();
                string sortText = cmbSort.SelectedItem?.ToString();

                var filteredData = CreditReportService.FilterAndSortData(rawData, filterText, sortText);

                ShowToast($"✅ عرض {filteredData.Count} عميل", "success");

                string html = CreditReportService.GenerateAdvancedHtml(filteredData);
                UIHelper.LoadLargeHtmlContent(webView, html);
            }
            catch (Exception ex)
            {
                ShowToast($"❌ خطأ: {ex.Message}", "error");
                CreditFormHelper.ShowError(ex.Message);
            }
            finally
            {
                btnRun.Text = "🚀 تشغيل XGBoost";
            }
        }

        private void ShowToast(string message, string type)
        {
            // تحديث الليبل القديم (احتياطي)
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(new Action(() => lblStatus.Text = message));
            }
            else
            {
                lblStatus.Text = message;
            }

            // استدعاء التوست في الويوفيو
            if (webView?.CoreWebView2 != null)
            {
                string safeMsg = message.Replace("'", "\\'").Replace("\"", "\\\"");
                webView.CoreWebView2.ExecuteScriptAsync($"showToast('{safeMsg}', '{type}')");
            }
        }

        private void ShowNoDataMessage()
        {
            webView.CoreWebView2.NavigateToString(@"
                <html dir='rtl'>
                <head>
                    <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css'>
                    <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.0/font/bootstrap-icons.css'>
                    <style>
                        body { font-family: 'Segoe UI'; padding: 50px; text-align: center; background-color: #f5f5f5; }
                        .no-data-icon { font-size: 5rem; color: #ccc; margin-bottom: 20px; }
                    </style>
                </head>
                <body>
                    <div class='container mt-5'>
                        <i class='bi bi-inbox no-data-icon'></i>
                        <h2 class='text-muted'>لا توجد بيانات</h2>
                        <p class='lead'>تأكد من وجود عملاء بمعاملات مالية في النظام</p>
                    </div>
                </body>
                </html>");
        }

        // Event Handlers
        private async void btnRun_Click(object sender, EventArgs e)
        {
            await LoadCreditAnalysisAsync();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            string fileName = $"تقرير_مخاطر_الائتمان_{DateTime.Now:yyyyMMdd}.pdf";

            await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, fileName, ShowToast);
        }

        // وظيفة حفظ PDF الموحدة (يمكن نسخها إلى باقي الواجهات)

        private void CreditRiskForm_Load(object sender, EventArgs e)
        {
            // تم نقل الإعدادات إلى Constructor
        }

        private void webView_Click(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}