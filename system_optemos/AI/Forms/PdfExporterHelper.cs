using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.AI.Forms
{
    public static class PdfExporterHelper
    {
        // دالة عامة لتصدير المحتوى إلى PDF
        // تقوم هذه الدالة بفتح نافذة الحفظ ثم الاستعداد للطباعة
        public static async Task ExportToPdfAsync(CoreWebView2 webView, string defaultFileName, Action<string, string> showToastCallback)
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                    saveDialog.FileName = defaultFileName;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        await PrepareAndPrintPdfAsync(webView, saveDialog.FileName, showToastCallback);
                    }
                }
            }
            catch (Exception ex)
            {
                showToastCallback?.Invoke($"❌ خطأ أثناء التصدير: {ex.Message}", "error");
            }
        }

        // الدالة الأساسية التي تحتوي على منطق التحضير والطباعة )
        private static async Task PrepareAndPrintPdfAsync(CoreWebView2 webView, string fileName, Action<string, string> showToastCallback)
        {
            try
            {
                showToastCallback?.Invoke("🖨️ جاري تحضير ملف PDF ", "info");

                // 1. حقن CSS لإزالة القيود وملء الصفحة وضبط الطباعة A4 Landscape
                string cssFix = @"
                    @media print {
                        /* إجبار الورقة على حجم A4 أفقي لملائمة المخططات */
                        @page {
                            size: A4 landscape; 
                            margin: 0;
                        }
/* !important: أمر قوي يجبر المتصفح على تطبيق هذا التنسيق وتجاهل أي تنسيقات أخرى قد تكون معرفة مسبقاً في ملفات CSS الأخرى.*/
/*
overflow: يتحكم في ما يحدث عند تجاوز المحتوى لحاويته.
visible: يجعل أي محتوى زائد ظاهراً ولا يتم قصه (Clip).
*/
                        body { 
                            margin: 0 !important; 
                            padding: 10px !important; 
                            overflow: visible !important; 
                            -webkit-print-color-adjust: exact; 
                        }
                        
                        /* إخفاء الأزرار والعناصر غير المرغوبة */
                        .btn, .export-btn, .no-print, .panelHeader, .pnlFilters { 
                            display: none !important; 
                        }

                        /* إجبار المخططات والحاويات على ملء العرض */
                        .card, .container { 
                            width: 100% !important; 
                            max-width: 100% !important; 
                            height: auto !important;
                            page-break-inside: avoid; 
                            border: none !important;
                            box-shadow: none !important;
                        }

                        /* تحسين جودة المخططات (Canvas) */
                        canvas {
                            width: 100% !important;
                            height: auto !important;
                            max-height: 800px !important; 
                            display: block !important;
                            page-break-inside: avoid;
                        }
                    }
                ";

                // 2. حقن السكريبت لتعديل حجم Chart.js من الداخل لزيادة الدقة
                string jsResizeFix = @"
                    (function() {
                        // جعل الحاويات تأخذ العرض الكامل
                        var containers = document.querySelectorAll('.card, .container');
                        containers.forEach(c => {
                            c.style.width = '100%';
                            c.style.maxWidth = '100%';
                        });

                        // معالجة المخططات (Charts) لتكبير حجمها قبل الطباعة
                        if (typeof Chart !== 'undefined' && Chart.instances) {
                            Chart.instances.forEach(function(chart) {
                                chart.options.responsive = false;
                                chart.options.maintainAspectRatio = false;
                                chart.canvas.style.width = '1100px'; // عرض كبير لدقة عالية
                                chart.canvas.style.height = '800px';
                                chart.resize();
                            });
                        }
                    })();
                ";

                // تنفيذ التحضيرات (حقن CSS و JS)
                await webView.ExecuteScriptAsync($"document.head.insertAdjacentHTML('beforeend', '<style>{cssFix}</style>');");
                await webView.ExecuteScriptAsync(jsResizeFix);

                // تأخير بسيط لضمان اكتمال إعادة الرسم
                await Task.Delay(500);

                //  الطباعة الفعلية
                // 
                await webView.PrintToPdfAsync(fileName);

                showToastCallback?.Invoke("✅ تم حفظ الملف بنجاح", "success");
            }
            catch (Exception ex)
            {
                showToastCallback?.Invoke($" خطأ: {ex.Message}", "error");
            }
        }
    }
}