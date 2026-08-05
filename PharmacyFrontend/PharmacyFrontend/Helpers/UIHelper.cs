//Helpers/UIHelper
using Microsoft.Web.WebView2.WinForms;
using System;
using System.IO;
using System.Windows.Forms;

namespace PharmacyFrontend.Helpers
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
            Application.DoEvents(); // لتحديث الواجهة فوراً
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

        // ---------------------------------------------------------
        // الدالة الجديدة: لعرض بيانات ضخمة عبر ملف مؤقت
        // ---------------------------------------------------------
        public static void LoadLargeHtmlContent(WebView2 webView, string htmlContent)
        {
            if (webView == null || webView.CoreWebView2 == null) return;

            try
            {
                // 1. إنشاء ملف HTML مؤقت في مجلد Temp
                string tempPath = Path.Combine(Path.GetTempPath(), $"pharmacy_dashboard_{Guid.NewGuid()}.html");

                // 2. كتابة محتوى HTML داخل الملف
                File.WriteAllText(tempPath, htmlContent, System.Text.Encoding.UTF8);

                // 3. تحويل مسار الملف إلى صيغة URL صالحة للمتصفح (file:///)
                Uri fileUri = new Uri(tempPath);

                // 4. أمر المتصفح بفتح الملف (يدعم بيانات ضخمة)
                webView.CoreWebView2.Navigate(fileUri.AbsoluteUri);
            }
            catch (Exception ex)
            {
                // في حال وجود خطأ، يمكنك إظهاره هنا
                MessageBox.Show($"خطأ أثناء تحميل البيانات: {ex.Message}");
            }
        }
    }
}