using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using system_optemos.AI.Forms.Helpers;
using system_optemos.AI.Forms.Services;
using system_optemos.AI.Helpers;
using system_optemos.AI.Services;
namespace system_optemos.AI.Forms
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
            Color primaryColor = Color.FromArgb(6, 0, 139); 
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
            // EnsureCoreWebView2Async هو طريقة غير متزامنة تُضمن تهيئة محرك CoreWebView2 قبل استخدامه
            await webView.EnsureCoreWebView2Async(null);
            //null تعني استخدام إعدادات افتراضية
            // حقن كود JavaScript لتنظيم الإشعارات (Toast) لضمان عملها دائماً
            // هذا يجعل الرسائل جذابة وغير مُجمّدة للنظام
            // ExecuteScriptAsync يُنفذ كود JavaScript داخل صفحة الويب
            //window.showToast يُنشئ دالة عامة يمكن استدعاؤها من C#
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
            /*
             document.createElement('div'): لإنشاء صندوق الإشعار.
document.body.appendChild(toast): لإضافة الإشعار لصفحة الويب.
document.body.removeChild(toast): لحذف الإشعار بعد انتهاء مهمته.
             */
            await LoadCreditAnalysisAsync();
        }

        private async Task LoadCreditAnalysisAsync()
        {
            try
            {
                // استخدام الإشعار الجذاب بدلاً من تجميد الواجهة
                ShowToast("جــاري الاتـــصال بــنمــوذج التنبؤ بمخاطر تسديدات العملاء", "info");

    
                var result = await _apiService.GetDataAsync("/analytics/customer-credit-analysis");

                if (result["error"] != null)
                {
                    ShowToast($"❌ خطأ: {result["error"]}", "error");
                    return;
                }

                var rawData = result["data"] as JArray;
                // التحقق من وجود بيانات قبل المتابعة
                if (rawData == null || !rawData.HasValues)
                {
                    ShowToast("⚠️ لا توجد بيانات عملاء", "warning");
                    ShowNoDataMessage();
                    return;
                }

                ShowToast($"✅ تم استلام {rawData.Count} العملاء  جاري التحليل...", "info");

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
                //CreditFormHelper.ShowError(ex.Message);
            }
            finally
            {
                btnRun.Text = "🚀 تشغيل XGBoost";
            }
        }

        // وظيفة عرض الرسائل الجذابة (Toasts) في الواجهة
        // ShowToast. وظيفتها الأساسية هي الجمع بين تحديث واجهة برنامج الويندوز (Windows Forms)
        // وإرسال أمر لمتصفح الويب (WebView2)
        // لإظهار الإشعار الجميل الذي كتبناه سابقاً.
        private void ShowToast(string message, string type)
        {
          
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(new Action(() => lblStatus.Text = message));
            }
            else
            {
                lblStatus.Text = message;
            }

          
            if (webView?.CoreWebView2 != null)
            {
                // تأمين الرسالة من علامات الاقتباس لتجنب كسر جافا سكريبت
                // منع أخطاء JavaScript عند وجود علامات اقتباس في النص
                string safeMsg = message.Replace("'", "\\'").Replace("\"", "\\\"");
                // ExecuteScriptAsync ينفذ كود JavaScript داخل صفحة الويب
                // showToast هو دالة JavaScript التي أنشأناها في InitializeAsync
                webView.CoreWebView2.ExecuteScriptAsync($"showToast('{safeMsg}', '{type}')");
            }
        }

        private void ShowNoDataMessage()
        {
            //بتحميل وعرض محتوى صفحة HTML بسيطة داخل WebView2 لإعلام المستخدم بعدم وجود بيانات العملاء
            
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
                        <p class='lead'>تأكد من وجود عملاء في النظام</p>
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
            string fileName = $"تقرير_مخاطر_تسديدات_العملاء{DateTime.Now:yyyyMMdd}.pdf";

            await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, fileName, ShowToast);
        }

   
        private void CreditRiskForm_Load(object sender, EventArgs e)
        {
            
        }

        private void webView_Click(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}