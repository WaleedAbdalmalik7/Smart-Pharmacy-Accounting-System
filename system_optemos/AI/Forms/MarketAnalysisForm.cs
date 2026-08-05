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
using system_optemos.AI.Helpers;
using system_optemos.AI.Services;

namespace system_optemos.AI.Forms
{
    public partial class MarketAnalysisForm : Form
    {
        private readonly ApiService _apiService = new ApiService();

        public MarketAnalysisForm()
        {
            InitializeComponent();
            ApplyThemeColors();
            InitializeAsync();
        }

        private void ApplyThemeColors()
        {
            panelHeader.BackColor = Color.FromArgb(6, 0, 139);
            btnForecastCat.BackColor = Color.FromArgb(253, 253, 253);
            btnForecastCat.ForeColor = Color.FromArgb(6, 0, 139);
            btnGlobal.BackColor = Color.FromArgb(253, 253, 253);
            btnGlobal.ForeColor = Color.FromArgb(6, 0, 139);
        }

        private async void InitializeAsync()
        {
            await webView.EnsureCoreWebView2Async(null);

            // حقن التوست
            // إصلاح: تحسين تصميم التوست ليكون أكثر جاذبية واحترافية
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

            await LoadCategoriesAsync();
            LoadWelcome(); // إظهار شاشة ترحيب
        }

        private void LoadWelcome()
        {
            webView.CoreWebView2.NavigateToString(@"
                <html dir='rtl'><body style='text-align:center; padding:50px; font-family:Segoe UI'>
                <h1 style='color:#1a237e'>تحليل حركة السوق والفئات</h1>
          
                </body></html>");
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var response = await _apiService.GetDataAsync("/analytics/categories-list");
                if (response?["data"] == null) return;

                var items = response["data"];
                cmbCategories.Items.Clear();
                cmbCategories.BeginUpdate();

                foreach (var item in items)
                {
                    string groupId = item["group_id"]?.ToString() ?? "";
                    string groupName = item["group_name_arabic"]?.ToString() ?? "غير معروف";
                    cmbCategories.Items.Add($"{groupId} - {groupName}");
                }

                cmbCategories.EndUpdate();
                if (cmbCategories.Items.Count > 0) cmbCategories.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                // إصلاح: استخدام ex لعرض الخطأ
                ShowToast($"❌ خطأ: {ex.Message}", "error");
            }
            
            finally
            {
              ResetButtonState();
            }
        }
        private void ResetButtonState()
        {
            if (btnGlobal.InvokeRequired) { btnGlobal.Invoke(new Action(ResetButtonState)); return; }
            btnGlobal.Enabled = true;
            btnGlobal.Text = "عرض التقرير";
            this.UseWaitCursor = false;
        }
        private async void btnForecastCat_Click(object sender, EventArgs e)
        {
            if (!btnForecastCat.Enabled) return;
            btnForecastCat.Enabled = false;

            await LoadCategoryForecastAsync();
        }

        private async Task LoadCategoryForecastAsync()
        {
            if (cmbCategories.SelectedItem == null)
            {
                ShowToast("⚠️ الرجاء اختيار فئة أولاً", "warning");
                btnForecastCat.Enabled = true;
                return;
            }

            try
            {
                ShowToast("🔄 جاري التنبؤ...", "info");
                string selectedText = cmbCategories.SelectedItem.ToString();
                string catId = selectedText.Split('-')[0].Trim();
                int days = (int)numForecastDays.Value;

                var result = await _apiService.GetDataAsync($"/forecast/category-demand/{catId}?days={days}");
                var rawData = result?["data"];

                if (rawData is JArray forecastData)
                {
                    string html = HtmlGenerator.GetForecastHtml($"تنبؤات الفئة: {selectedText}", forecastData);
                    UIHelper.LoadLargeHtmlContent(webView, html);
                    ShowToast(" تم عرض التنبؤ", "success");
                }
                else if (rawData is JObject errorObj && errorObj["error"] != null)
                {
                    ShowToast($" {errorObj["error"]}", "warning");
                }
                else
                {
                    ShowToast(" تنسيق البيانات غير متوقع", "error");
                }
            }
            catch (Exception ex)
            {
                ShowToast($" خطأ: {ex.Message}", "error");
            }
            finally
            {
                btnForecastCat.Enabled = true;
            }
        }

        private async void btnGlobal_Click(object sender, EventArgs e)
        {
            if (!btnGlobal.Enabled) return;
            btnGlobal.Enabled = false;

            await LoadGlobalDemandAsync();
        }

        private async Task LoadGlobalDemandAsync()
        {
            try
            {
                ShowToast("🔄 جاري جلب البيانات...", "info");
                var result = await _apiService.GetDataAsync("/analytics/global-demand");

                if (result == null)
                {
                    ShowToast(" لم يتم استلام أي استجابة", "error");
                    return;
                }

                var data = result["data"];

                if (data == null)
                {
                    ShowToast(" البيانات فارغة", "error");
                    return;
                }

                if (data is JArray arr && arr.Count > 0)
                {
                    string html = HtmlGenerator.GetMarketAnalysisHtml("أكثر الأدوية طلباً", data);
                    UIHelper.LoadLargeHtmlContent(webView, html);
                    ShowToast(" تم عرض التحليل", "success");
                }
                else
                {
                    ShowToast(" المصفوفة فارغة", "warning");
                }
            }
            catch (Exception ex)
            {
                ShowToast($"❌ خطأ: {ex.Message}", "error");
            }
            finally
            {
                btnGlobal.Enabled = true;
            }
        }

        private void ShowToast(string message, string type)
        {
            if (webView?.CoreWebView2 != null)
            {
                string safeMsg = message.Replace("'", "\\'").Replace("\"", "\\\"");
                webView.CoreWebView2.ExecuteScriptAsync($"showToast('{safeMsg}', '{type}')");
            }
        }


        private async Task PrepareAndPrintPdf(string fileName)
        {
            try
            {
                ShowToast("🖨️ جاري حفظ ملف PDF عالي الجودة...", "info");

                // 1. حقن CSS لضمان عرض المخططات بدقة
                string scriptFix = @"
                    @media print {
                        body { 
                            margin: 0 !important; 
                            padding: 0 !important; 
                            width: 210mm !important; 
                            height: 297mm !important; 
                            overflow: visible !important; 
                            -webkit-print-color-adjust: exact;
                        }
                        canvas { 
                            max-width: 700px !important; 
                            max-height: 500px !important; 
                            display: block !important; 
                            page-break-inside: avoid; 
                            margin: 10px auto !important; 
                        }
                        .card, .container, .report-section, .dashboard-card, .row, .col-md-12 { 
                            width: 100% !important; 
                            max-width: 100% !important; 
                            margin: 0 !important; 
                            page-break-inside: avoid; 
                        }
                        .btn, .export-btn, .no-print { 
                            display: none !important; 
                        }
                    }
                ";

  
                await webView.CoreWebView2.ExecuteScriptAsync($"document.head.insertAdjacentHTML('beforeend', '<style>{scriptFix}</style>');");

          
                await Task.Delay(100);

                // 2. طباعة (استخدام الدالة الأساسية لضمان التوافق)
                await webView.CoreWebView2.PrintToPdfAsync(fileName);

                ShowToast("✅ تم حفظ الملف بنجاح", "success");
            }
            catch (Exception ex)
            {
            
                ShowToast(" حدث خطأ أثناء الطباعة، جاري المحاولة...", "warning");
                try
                {
                    await webView.CoreWebView2.PrintToPdfAsync(fileName);
                    ShowToast("✅ تم الحفظ (وضع الطوارئ)", "success");
                }
                catch
                {
                    ShowToast("❌ فشل الطباعة", "error");
                    throw;
                }
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, $"تصنيف اعلى الاصناف طلبا_{DateTime.Now:yyyyMMdd}.pdf", ShowToast);
        }

        private void webView_Click(object sender, EventArgs e)
        {

        }

        private void MarketAnalysisForm_Load(object sender, EventArgs e)
        {

        }
    }
}