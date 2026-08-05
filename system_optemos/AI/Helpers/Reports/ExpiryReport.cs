using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports
{

    public static class ExpiryReport
    {
        public static string Generate(string title, JToken expiryData, JToken lossData = null)
        {
            // استدعاء الأقسام من الملفات الأخرى
            string financialSectionHtml = ExpiryFinancialSection.Generate(lossData);
            string riskSectionHtml = ExpiryRiskSection.Generate(lossData);
            string expirySectionHtml = ExpiryItemsSection.Generate(expiryData);

            // هيكل الصفحة الكامل (CSS, Scripts, Layout)
            return $@"
<!DOCTYPE html>
<html dir='rtl' data-bs-theme='light'>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1'>
    <title>{title}</title>
    <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.rtl.min.css'>
    <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css'>
    <script src='https://cdn.jsdelivr.net/npm/chart.js'></script>
    <style>
        :root {{
            --primary: #1a237e;
            --secondary: #3949ab;
            --success: #4caf50;
            --warning: #ff9800;
            --danger: #f44336;
        }}
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }}
        .dashboard-card {{
            background: rgba(255, 255, 255, 0.95);
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
            padding: 25px;
            margin-bottom: 20px;
        }}
        [data-bs-theme='dark'] .dashboard-card {{
            background: rgba(33, 37, 41, 0.95);
            color: #fff;
        }}
        .report-section {{
            background: white;
            padding: 25px;
            border-radius: 12px;
            border: 1px solid #dee2e6;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
        }}
        .export-btn {{
            transition: all 0.3s ease;
            border: none;
            padding: 10px 20px;
            margin: 5px;
            border-radius: 8px;
            color: white;
            font-weight: bold;
            cursor: pointer;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }}
        .export-btn:hover {{
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }}
        .prof-table {{
            width: 100%;
            border-collapse: collapse;
        }}
        .prof-table th {{
            background: var(--primary);
            color: white;
            padding: 15px;
            text-align: right;
        }}
        .prof-table td {{
            padding: 12px;
            border-bottom: 1px solid #dee2e6;
        }}
        .prof-table tr:hover {{
            background-color: #f8f9fa;
        }}
        @media print {{
            #loading-msg, .export-btn, .no-print {{
                display: none !important;
            }}
            body {{
                background: white;
                padding: 0;
            }}
        }}
    </style>
</head>
<body>
    <div class='container-fluid'>
        <div class='dashboard-card'>
            <div class='d-flex justify-content-between align-items-center mb-4'>
                <h2 class='text-primary mb-0'><i class='bi bi-exclamation-triangle-fill'></i> {title}</h2>
                <div>
                    <button class='btn btn-success export-btn' onclick=""prepareAndPrint('all')"">
                        <i class='bi bi-file-earmark-pdf'></i> تصدير الكامل
                    </button>
                    <button onclick='toggleTheme()' class='btn btn-outline-secondary btn-sm ms-2'>
                        <i class='bi bi-moon-stars'></i>
                    </button>
                </div>
            </div>

            {financialSectionHtml}
            {riskSectionHtml}
            {expirySectionHtml}
        </div>
    </div>

    <div id='loading-msg' style='display:none; position:fixed; top:0; left:0; width:100%; height:100%; background:rgba(255,255,255,0.95); z-index:9999; text-align:center; padding-top:20%;'>
        <div class='spinner-border text-primary mb-3' role='status'></div>
        <h3 style='color:var(--primary);'>جاري إنشاء ملف PDF...</h3>
        <p class='text-muted'>قد يستغرق هذا بضع ثوانٍ</p>
    </div>

    <script src='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js'></script>
    <script>
        function toggleTheme() {{
            const html = document.documentElement;
            const currentTheme = html.getAttribute('data-bs-theme');
            const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
            html.setAttribute('data-bs-theme', newTheme);
            localStorage.setItem('theme', newTheme);
        }}
        
        document.addEventListener('DOMContentLoaded', () => {{
            const savedTheme = localStorage.getItem('theme') || 'light';
            document.documentElement.setAttribute('data-bs-theme', savedTheme);
        }});

        window.prepareAndPrint = function(mode) {{
            document.getElementById('loading-msg').style.display = 'block';
            var btns = document.querySelectorAll('.export-btn');
            btns.forEach(function(b) {{ b.style.display = 'none'; }});

            setTimeout(function() {{
                var sections = document.querySelectorAll('.report-section');
                sections.forEach(function(sec) {{ sec.style.display = 'none'; }});

                if (mode === 'all') {{
                    sections.forEach(function(sec) {{ sec.style.display = 'block'; }});
                }} else {{
                    var target = document.getElementById('section-' + mode);
                    if (target) target.style.display = 'block';
                }}

                window.chrome.webview.postMessage('PRINT-' + mode); 
            }}, 500);
        }};

        window.restoreView = function() {{
            document.getElementById('loading-msg').style.display = 'none';
            document.querySelectorAll('.export-btn').forEach(function(b) {{ b.style.display = 'inline-block'; }});
        }};
    </script>
</body>
</html>";
        }
    }
}