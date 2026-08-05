using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
namespace system_optemos.AI.Helpers
{

    public static class UIHelper
    {
        // بدء حالة التحميل (تعطيل الزر وتغيير المؤشر)
        public static void SetLoading(Control btnAction, Form parentForm, bool isLoading)
        {
           
            if (parentForm.InvokeRequired)
            {
                parentForm.Invoke(new Action(() => SetLoading(btnAction, parentForm, isLoading)));
                return;
            }

            parentForm.UseWaitCursor = isLoading;
            if (btnAction != null)
            {
                btnAction.Enabled = !isLoading;
                // إضافة نص التحميل للزر
                if (isLoading) btnAction.Text = "جاري التحميل...";
            }

            Application.DoEvents();

            //ResetButton( btnAction,  "originalText");
        }

        // إعادة الزر لحالته الطبيعية
        public static void ResetButton(Button btn, string originalText)
        {
            if (btn.InvokeRequired)
            {
                btn.Invoke(new Action(() => ResetButton(btn, originalText)));
                return;
            }
            btn.Enabled = true;
            btn.Text = originalText;
        }


        // تعرض بيانات ضخمة عبر ملف مؤقت

        public static void LoadLargeHtmlContent(WebView2 webView, string htmlContent)
        {
            if (webView == null || webView.CoreWebView2 == null) return;

            try
            {
       
                string tempPath = Path.Combine(Path.GetTempPath(), $"pharmacy_dashboard_{Guid.NewGuid()}.html");

             // 
                File.WriteAllText(tempPath, htmlContent, System.Text.Encoding.UTF8);

                Uri fileUri = new Uri(tempPath);

              
                webView.CoreWebView2.Navigate(fileUri.AbsoluteUri);
            }
            catch (Exception ex)
            {
           
                MessageBox.Show($"خطأ أثناء تحميل البيانات: {ex.Message}");
            }
        }
    }
}