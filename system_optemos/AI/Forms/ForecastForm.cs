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

    public partial class ForecastForm : Form
    {
        private readonly ApiService _apiService = new ApiService();

        public ForecastForm()
        {
            InitializeComponent();
            ApplyThemeColors();
            InitializeAsync();
        }

        private void ApplyThemeColors()
        {
            panelHeader.BackColor = Color.FromArgb(6, 0, 139);
            btnRun.BackColor = Color.FromArgb(253, 253, 253);
            btnRun.ForeColor = Color.FromArgb(6, 0, 139);
            btnExport.BackColor = Color.FromArgb(253, 253, 253);
            btnExport.ForeColor = Color.FromArgb(6, 0, 139);
        }

        private async void InitializeAsync()
        {
            await webView.EnsureCoreWebView2Async(null);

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

            // تحميل القائمة فقط، عدم تشغيل التنبؤ
            await LoadDrugsAsync();
            LoadWelcome(); // إظهار شاشة الترحيب
        }

        private async Task LoadDrugsAsync()
        {
            try
            {
                var response = await _apiService.GetDataAsync("/drugs/list");
                if (response?["data"] == null) return;

                var items = response["data"];
                cmbDrugs.Items.Clear();
                cmbDrugs.BeginUpdate();

                foreach (var item in items)
                {
                    string itemId = item["item_id"]?.ToString() ?? "";
                    string itemName = item["item_name_arabic"]?.ToString() ?? "غير معروف";
                    cmbDrugs.Items.Add($"{itemId} - {itemName}");
                }

                cmbDrugs.EndUpdate();
                if (cmbDrugs.Items.Count > 0) cmbDrugs.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                // إصلاح: استخدام ex لعرض الخطأ
                ShowToast($"❌ خطأ: {ex.Message}", "error");
            }
        }

        private void LoadWelcome()
        {
            webView.CoreWebView2.NavigateToString(@"
                <html dir='rtl'><body style='text-align:center; padding:50px; font-family:Segoe UI'>
                <h1 style='color:#1a237e'>التنبؤات</h1>
                <p>اختر دواء واضغط 'عرض التنبؤ'</p>
                </body></html>");
        }

        private async void btnRun_Click(object sender, EventArgs e)
        {
            if (!btnRun.Enabled) return;
            btnRun.Enabled = false;

            await LoadForecastAsync();
        }

        private async Task LoadForecastAsync()
        {
            if (cmbDrugs.SelectedItem == null)
            {
                ShowToast(" الرجاء اختيار دواء أولاً", "warning");
                btnRun.Enabled = true;
                return;
            }

            try
            {
                ShowToast(" جاري التنبؤ...", "info");
                UIHelper.SetLoading(btnRun, this, true);

                string selectedText = cmbDrugs.SelectedItem.ToString();
                string drugId = selectedText.Split('-')[0].Trim();
                int days = (int)numDays.Value;

                var result = await _apiService.GetDataAsync($"/forecast/sales/{drugId}?days={days}");

                if (result?["data"]?["forecast"] == null)
                {
                    string error = result?["data"]?["error"]?.ToString() ?? "لا توجد بيانات كافية.";
                    ShowToast($" {error}", "warning");
                    return;
                }

                var forecastData = result["data"]["forecast"];
                string html = HtmlGenerator.GetForecastHtml("تنبؤ مبيعات الدواء", forecastData);
                UIHelper.LoadLargeHtmlContent(webView, html);
                ShowToast(" تم عرض التنبؤ", "success");
            }
            catch (Exception ex)
            {
                ShowToast($"❌ خطأ: {ex.Message}", "error");
            }
            finally
            {
                UIHelper.SetLoading(btnRun, this, false);
                btnRun.Enabled = true;
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            await PdfExporterHelper.ExportToPdfAsync(webView.CoreWebView2, $"تنبؤ_{DateTime.Now:yyyyMMdd}.pdf", ShowToast);
        }


        private void ShowToast(string message, string type)
        {
            if (webView?.CoreWebView2 != null)
            {
                string safeMsg = message.Replace("'", "\\'").Replace("\"", "\\\"");
                webView.CoreWebView2.ExecuteScriptAsync($"showToast('{safeMsg}', '{type}')");
            }
        }

        private void ForecastForm_Load(object sender, EventArgs e)
        {

        }
    }
}