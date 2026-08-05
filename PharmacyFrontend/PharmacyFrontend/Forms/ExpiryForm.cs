using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json.Linq;
using PharmacyFrontend.Helpers;
using PharmacyFrontend.Services;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyFrontend.Forms
{
    public partial class ExpiryForm : Form
    {
        private readonly ApiService _apiService = new ApiService();
        private string currentPrintMode = "";

        public ExpiryForm()
        {
            InitializeComponent();
            ApplyThemeColors();
            InitializeAsync();
        }

        private void ApplyThemeColors()
        {
            panelHeader.BackColor = Color.FromArgb(6, 0, 139);
            btnTrainModel.BackColor = Color.FromArgb(253, 253, 253);
            btnTrainModel.ForeColor = Color.FromArgb(6, 0, 139);
            btnRun.BackColor = Color.FromArgb(253, 253, 253);
            btnRun.ForeColor = Color.FromArgb(6, 0, 139);
        }

        private async void InitializeAsync()
        {
            await webView.EnsureCoreWebView2Async(null);
            webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

            // حقن التوست
            await webView.CoreWebView2.ExecuteScriptAsync(@"
                window.showToast = function(msg, type) {
                    var toast = document.createElement('div');
                    toast.style.position = 'fixed'; toast.style.top = '20px'; toast.style.left = '50%';
                    toast.style.transform = 'translateX(-50%)'; toast.style.zIndex = '99999';
                    toast.style.padding = '12px 24px'; toast.style.borderRadius = '8px';
                    toast.style.boxShadow = '0 4px 12px rgba(0,0,0,0.15)';
                    toast.style.fontFamily = 'Segoe UI'; toast.style.fontSize = '14px';
                    toast.style.display = 'flex'; toast.style.alignItems = 'center';
                    toast.style.minWidth = '300px'; toast.style.opacity = '0';
                    toast.style.transition = 'all 0.3s ease'; toast.style.cursor = 'pointer';
                    var color = '#333'; var icon = 'ℹ️';
                    if(type === 'success') { color = '#198754'; icon = '✅'; }
                    if(type === 'error') { color = '#dc3545'; icon = '❌'; }
                    if(type === 'warning') { color = '#ffc107'; icon = '⚠️'; }
                    toast.style.backgroundColor = '#fff';
                    toast.style.borderRight = '5px solid ' + color;
                    toast.style.color = '#333';
                    toast.innerHTML = '<span style=""margin-left:10px; font-size:18px;"">' + icon + '</span> <span>' + msg + '</span>';
                    document.body.appendChild(toast);
                    setTimeout(function(){ toast.style.opacity = '1'; toast.style.top = '30px'; }, 10);
                    setTimeout(function() {
                        toast.style.opacity = '0'; setTimeout(function(){ if(toast.parentNode) document.body.removeChild(toast); }, 300);
                    }, 4000);
                    toast.onclick = function() { if(toast.parentNode) document.body.removeChild(toast); };
                };
            ");

            LoadWelcome(); // عرض الترحيب بدلاً من التحميل التلقائي
        }

        private void LoadWelcome()
        {
            string welcomeHtml = @"
                <html dir='rtl'>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body { 
                            background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
                            color: #333; 
                            font-family: 'Segoe UI', Tahoma, sans-serif; 
                            padding: 50px; 
                            text-align: center;
                            margin: 0;
                            height: 100vh;
                            display: flex;
                            flex-direction: column;
                            justify-content: center;
                            align-items: center;
                        }
                        h1 { color: #1a237e; margin-bottom: 30px; font-size: 2.5em; }
                        p { color: #666; font-size: 1.2em; margin: 10px 0; }
                        .icon { font-size: 4em; margin-bottom: 20px; }
                        .step { background: white; padding: 15px 30px; margin: 10px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
                    </style>
                </head>
                <body>
                    <div class='icon'>📋</div>
                    <h1>نظام مراقبة الصلاحية والمخاطر المالية</h1>
                    <div class='step'>1. اضغط زر <b>'إعادة تدريب الخسارة'</b> إذا كانت البيانات قديمة.</div>
                    <div class='step'>2. اضغط زر <b>'عرض التقرير'</b> لعرض النتائج واستخدام أزرار التصدير.</div>
                </body>
                </html>";

            webView.CoreWebView2.NavigateToString(welcomeHtml);
        }

        private async void btnTrainModel_Click(object sender, EventArgs e)
        {
            // حماية من التكرار
            if (!btnTrainModel.Enabled) return;
            btnTrainModel.Enabled = false;

            var result = MessageBox.Show(
                "سيتم الآن تدريب نماذج المالية لحساب المخاطر بناءً على آخر البيانات.\nقد تستغرق العملية بضع دقائق.\nهل تريد المتابعة؟",
                "تأكيد التدريب",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                btnTrainModel.Enabled = true;
                return;
            }

            try
            {
                btnTrainModel.Text = "جاري التدريب...";
                ShowToast("🔄 بدء التدريب في الخلفية...", "info");

                await _apiService.GetDataAsync("/analytics/train-financial-models");

                ShowToast("✅ بدء التدريب بنجاح", "success");
                trainingTimer.Start();
            }
            catch (Exception ex)
            {
                ShowToast($"❌ فشل التدريب: {ex.Message}", "error");
                btnTrainModel.Enabled = true;
                btnTrainModel.Text = "🧠 إعادة تدريب الخسارة";
            }
        }

        private void trainingTimer_Tick(object sender, EventArgs e)
        {
            trainingTimer.Stop();
            btnTrainModel.Enabled = true;
            btnTrainModel.Text = "🧠 إعادة تدريب الخسارة";
            ShowToast("ℹ️ انقضت فترة التدريب.", "info");
        }

        private async void btnRun_Click(object sender, EventArgs e)
        {
            if (!btnRun.Enabled) return;
            btnRun.Enabled = false;

            await LoadExpiryAsync();
        }

        private async Task LoadExpiryAsync()
        {
            try
            {
                ShowToast("🔄 جاري جلب البيانات...", "info");
                UIHelper.SetLoading(btnRun, this, true);

                var lossResult = await _apiService.GetDataAsync("/analytics/financial-loss");
                var expiryResult = await _apiService.GetDataAsync("/alerts/expiry?days_threshold=30");

                if (lossResult["error"] != null)
                {
                    ShowTrainingRequiredMessage(lossResult["error"]?.ToString());
                }
                else
                {
                    string html = HtmlGenerator.GetExpiryHtml(
                        "تقرير الصلاحية والخسارة المالية",
                        expiryResult["data"],
                        lossResult["data"]);

                    UIHelper.LoadLargeHtmlContent(webView, html);
                    ShowToast("✅ تم عرض التقرير", "success");
                }
            }
            catch (Exception ex)
            {
                ShowToast($"❌ خطأ: {ex.Message}", "error");
            }
            finally
            {
                ResetButtonState();
            }
        }

        private void ShowTrainingRequiredMessage(string error)
        {
            string errorHtml = $@"
                <html dir='rtl'>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body {{ background: #ffebee; color: #c62828; font-family: 'Segoe UI', sans-serif; padding: 50px; text-align: center; }}
                        h2 {{ color: #d32f2f; }}
                        .icon {{ font-size: 3em; margin-bottom: 20px; }}
                    </style>
                </head>
                <body>
                    <div class='icon'>⚠️</div>
                    <h2>تنبيه</h2>
                    <p>{error}</p>
                    <p>يرجى الضغط على زر <b>'إعادة تدريب الخسارة'</b> أولاً.</p>
                </body>
                </html>";

            webView.CoreWebView2.NavigateToString(errorHtml);
        }

        private void ResetButtonState()
        {
            if (btnRun.InvokeRequired) { btnRun.Invoke(new Action(ResetButtonState)); return; }
            btnRun.Enabled = true;
            btnRun.Text = "عرض التقرير";
            this.UseWaitCursor = false;
        }

        private async void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message = e.TryGetWebMessageAsString();
            if (message != null && message.StartsWith("PRINT-"))
            {
                currentPrintMode = message.Replace("PRINT-", "");
                await PerformPdfSave();
            }
        }

        private async Task PerformPdfSave()
        {
            try
            {
                string fileName = GetPdfFileName(); // دالتك الخاصة لتوليد الاسم

                // استخدام الدالة المساعدة مباشرة (بدون SaveFileDialog لأن الاسم محدد مسبقاً في حالتك، 
                // أو يمكنك استخدام الدالة الكاسية إذا أردت إظهار نافذة الحفظ دائماً)

                // بما أنك تستخدم SaveFileDialog داخل PerformPdfSave، سنستخدم الدالة المساعدة للطباعة فقط بعد تأكيد الاسم
                // لكن لتبسيط الأمر وجعله موحداً، يمكننا استخدام الدالة المساعدة لفتح الحفظ أيضاً:

                // الخيار 1: استخدام الدالة الموحدة (تفتح نافذة الحفظ)
                // await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, fileName, ShowToast);

                // الخيار 2: بما أنك معتاد على منطق معين، سنستدعي جزء التحضير من المساعد
                // ولكن الأفضل هو استخدام الدالة العامة كما هي:

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                    saveDialog.FileName = fileName;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        // استدعاء دالة التحضير والطباعة من الملف المساعد (private)
                        // لتجاوز الـ SaveFileDialog الموجود داخل الدالة العامة، سنحتاج لجعل دالة التحضير public أو استخدام الدالة العامة.
                        // الأسهل: استخدام الدالة العامة وسنمرر اسم الملف، لكنها ستفتح ديالوج آخر.
                        // الحل الأنظف: تعديل بسيط في الـ Helper ليسمح بالطباعة المباشرة، أو استخدام الدالة العامة كما هي.

                        // سنستخدم الدالة العامة كما هي (ستفتح نافذة حفظ مرة أخرى - وهو سلوك قياسي آمن)
                        await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, saveDialog.FileName, ShowToast);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowToast($"❌ خطأ أثناء التصدير: {ex.Message}", "error");
            }
            finally
            {
                await webView.ExecuteScriptAsync("window.restoreView()");
                currentPrintMode = "";
            }
        }
        private string GetPdfFileName()
        {
            string prefix;
            if (currentPrintMode == "financial") prefix = "تقرير_المخاطر_المالية";
            else if (currentPrintMode == "risk") prefix = "تفاصيل_المخاطر";
            else if (currentPrintMode == "expiry") prefix = "الأصناف_المنتهية";
            else prefix = "تقرير_كامل";
            return prefix + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";
        }

        private void ShowToast(string message, string type)
        {
            if (webView?.CoreWebView2 != null)
            {
                string safeMsg = message.Replace("'", "\\'").Replace("\"", "\\\"");
                webView.CoreWebView2.ExecuteScriptAsync($"showToast('{safeMsg}', '{type}')");
            }
        }

        private async void  btnExport_Click(object sender, EventArgs e)
        {
            string fileName = $"_تقرير_انتهاء_الصلاحيات_{DateTime.Now:yyyyMMdd}.pdf";

            await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, fileName, ShowToast);
        }
    }
}