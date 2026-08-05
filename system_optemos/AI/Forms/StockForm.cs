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
    public partial class StockForm : Form
    {
        private readonly ApiService _apiService = new ApiService();

        // متغيرات لحل مشكلة العرض المخزن
        private JObject _lastSuccessfulData = null;

        public StockForm()
        {
            InitializeComponent();
            ApplyThemeColors();
            InitializeAsync();
        }

        private void ApplyThemeColors()
        {
            pnlFilters.BackColor = Color.FromArgb(6, 0, 139);
            btnUpdatePredictions.BackColor = Color.FromArgb(253, 253, 253);
            btnUpdatePredictions.ForeColor = Color.FromArgb(6, 0, 139);
            btnRebuildModels.BackColor = Color.FromArgb(253, 253, 253);
            btnRebuildModels.ForeColor = Color.FromArgb(6, 0, 139);
       
            btnExport.BackColor = Color.FromArgb(253, 253, 253);
            btnExport.ForeColor = Color.FromArgb(6, 0, 139);

            cardCrit.BackColor = Color.White;
            cardWarn.BackColor = Color.White;
            cardSafe.BackColor = Color.White;
            cardNear.BackColor = Color.White;
        }

    
        public void EnsureDataIsVisible()
        {
         
            if (_lastSuccessfulData != null)
            {
                // نقوم بإعادة توليد الـ HTML من البيانات المخزنة لإصلاح العرض
                string html = HtmlGenerator.GetStockoutDashboardHtml("نتائج التنبؤ بحركة مخزون الادوية", _lastSuccessfulData["data"]);
                UIHelper.LoadLargeHtmlContent(webView, html);
            }
            else
            {
              
                ShowWelcome();
            }
        }

        private async void InitializeAsync()
        {
            await webView.EnsureCoreWebView2Async(null);
            webView.DefaultBackgroundColor = System.Drawing.Color.White;

            // حقن دالة JavaScript لعرض رسائل Toast داخل الـ WebView، مما يسمح لنا بعرض إشعارات أنيقة للمستخدم دون الحاجة إلى نوافذ منبثقة منفص��ة.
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

            ShowWelcome();
        }

        private async void btnUpdatePredictions_Click(object sender, EventArgs e)
        {
           
            await RefreshPredictionsAsync();
        }

        private async void btnRebuildModels_Click(object sender, EventArgs e)
        {
            if (!btnRebuildModels.Enabled) return;
            btnRebuildModels.Enabled = false;
            await RebuildModelsAsync();
        }



        private async void btnExport_Click(object sender, EventArgs e)
        {
            await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, $"تقرير_المخزون_{DateTime.Now:yyyyMMdd}.pdf", ShowToast);
        }

        private async Task RefreshPredictionsAsync()
        {
            try
            {
               
                if (!btnUpdatePredictions.Enabled) return;

                btnUpdatePredictions.Enabled = false;
                ShowToast(" جاري تحديث التنبؤات...", "info");
                UIHelper.SetLoading(btnUpdatePredictions, this, true);

                int days = (int)numDays.Value;
                string risk = GetRiskFilterValue();

                
                string cacheBuster = DateTime.Now.Ticks.ToString();
                var result = await _apiService.GetDataAsync($"/analytics/dashboard?threshold_days={days}&risk_filter={risk}&_t={cacheBuster}");

                if (result?["kpi"] == null)
                {
                    ShowToast(" البيانات المستلمة فارغة.", "warning");
                    _lastSuccessfulData = null; 
                    return;
                }

             
                _lastSuccessfulData = result;

                UpdateKpiLabels(result["kpi"], result["nearest_stockout"]);
                await LoadDashboardData(result);
                ShowToast("✅ تم التحديث بنجاح", "success");
            }
            catch (Exception ex)
            {
                ShowToast($"❌ خطأ: {ex.Message}", "error");
            }
            finally
            {
                btnUpdatePredictions.Enabled = true;
                btnUpdatePredictions.Text = " تحديث التنبؤات";
                UIHelper.SetLoading(btnUpdatePredictions, this, false);
            }
        }

        private string GetRiskFilterValue()
        {
            string txtRisk = cmbRiskFilter.SelectedItem?.ToString() ?? "الكل";
            if (txtRisk.Contains("حرج")) return "حرج";
            if (txtRisk.Contains("تحذير")) return "تحذير";
            if (txtRisk.Contains("آمن")) return "آمن";
            return "all";
        }

        private void UpdateKpiLabels(JToken kpi, JToken nearestStockout)
        {
            lblCritical.Text = kpi["critical"]?.ToString() ?? "0";
            lblWarning.Text = kpi["warning"]?.ToString() ?? "0";
            lblSafe.Text = kpi["safe"]?.ToString() ?? "0";
            lblNearest.Text = nearestStockout?.ToString() ?? "0";
        }

        private async Task LoadDashboardData(JToken result)
        {
            if (result["data"] == null || !result["data"].Any())
            {
                ShowNoDataMessage();
                return;
            }

            string html = HtmlGenerator.GetStockoutDashboardHtml("نتائج التنبؤ بحركة المخزون", result["data"]);
            UIHelper.LoadLargeHtmlContent(webView, html);
        }

        private void ShowWelcome()
        {
            string welcomeHtml = @"
                <html dir='rtl'>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body { font-family: 'Segoe UI', sans-serif; text-align: center; padding: 50px; color: #666; }
                        .icon { font-size:4em; margin-bottom: 20px; }
                        h2 { color: #1a237e; margin-bottom: 10px; }
                    </style>
                </head>
                <body>
                    <div class='icon'>📦</div>
                    <h2> التنبؤ الذكي لحركة المخزون</h2>
                  
                </body>
                </html>";

            webView.CoreWebView2.NavigateToString(welcomeHtml);
        }

        private void ShowNoDataMessage()
        {
            string noDataHtml = @"
                <html dir='rtl'>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body { font-family: 'Segoe UI', sans-serif; text-align: center; padding: 50px; color: #666; }
                        .icon { font-size:4em; margin-bottom: 20px; }
                    </style>
                </head>
                <body>
                    <div class='icon'>📭</div>
                    <h2>لا توجد بيانات</h2>
                    <p>لا توجد بيانات لعرضها في هذا النطاق.</p>
                </body>
                </html>";

            webView.CoreWebView2.NavigateToString(noDataHtml);
        }

        private async Task RebuildModelsAsync()
        {
            
            if (!btnRebuildModels.Enabled) return;

            try
            {
                btnRebuildModels.Enabled = false;
                ShowToast("🧠 جاري بناء النماذج...", "info");
                UIHelper.SetLoading(btnRebuildModels, this, true);

                await _apiService.GetDataAsync("/analytics/train-models");

                ShowToast(" تم بناء النماذج بنجاح.", "success");

                // إجبار تحديث البيانات فوراً بعد انتهاء التدريب
                await RefreshPredictionsAsync();
            }
            catch (Exception ex)
            {
                ShowToast($"❌ فشل: {ex.Message}", "error");
            }
            finally
            {
                btnRebuildModels.Enabled = true;
                btnRebuildModels.Text = " تحديث التنبؤات";
                UIHelper.SetLoading(btnRebuildModels, this, false);
            
               
     
            }
        }

        // دالة الطباعة المصححة (تعيد Task)

        // دالة تحضير الطباعة (تعيد Task)

        private void ShowToast(string message, string type)
        {
            if (webView?.CoreWebView2 != null)
            {
                string safeMsg = message.Replace("'", "\\'").Replace("\"", "\\\"");
                webView.CoreWebView2.ExecuteScriptAsync($"showToast('{safeMsg}', '{type}')");
            }
        }

        private void topPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void StockForm_Load(object sender, EventArgs e)
        {

        }
    }
}