using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Core
{
   public static class HtmlBase
    {
        public static string GenerateBaseHtml(string title, string bodyContent, string summaryBox = "")
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE html>");
            sb.Append("<html dir='rtl' data-bs-theme='light'>");
            sb.Append("<head>");
            sb.Append("    <meta charset='utf-8'>");
            sb.Append("    <meta name='viewport' content='width=device-width, initial-scale=1'>");
            sb.Append($"    <title>{title}</title>");
            sb.Append("    <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.rtl.min.css'>");
            sb.Append("    <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css'>");
            sb.Append("    <script src='https://cdn.jsdelivr.net/npm/chart.js'></script>");
            sb.Append("    <style>");
            sb.Append("        :root {");
            sb.Append("            --primary: #1a237e;");
            sb.Append("            --secondary: #3949ab;");
            sb.Append("            --success: #4caf50;");
            sb.Append("            --warning: #ff9800;");
            sb.Append("            --danger: #f44336;");
            sb.Append("            --info: #2196f3;");
            sb.Append("            --light: #f8f9fa;");
            sb.Append("            --dark: #212529;");
            sb.Append("        }");
            sb.Append("        body {");
            sb.Append("            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;");
            sb.Append("            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);");
            sb.Append("            min-height: 100vh;");
            sb.Append("            padding: 20px;");
            sb.Append("        }");
            sb.Append("        .dashboard-card {");
            sb.Append("            background: rgba(255, 255, 255, 0.95);");
            sb.Append("            border-radius: 15px;");
            sb.Append("            box-shadow: 0 10px 30px rgba(0,0,0,0.2);");
            sb.Append("            backdrop-filter: blur(10px);");
            sb.Append("            border: none;");
            sb.Append("            padding: 25px;");
            sb.Append("        }");
            sb.Append("        .kpi-card {");
            sb.Append("            transition: transform 0.3s ease, box-shadow 0.3s ease;");
            sb.Append("            border: none;");
            sb.Append("            border-radius: 12px;");
            sb.Append("        }");
            sb.Append("        .kpi-card:hover {");
            sb.Append("            transform: translateY(-5px);");
            sb.Append("            box-shadow: 0 15px 35px rgba(0,0,0,0.1);");
            sb.Append("        }");
            sb.Append("        .chart-container {");
            sb.Append("            position: relative;");
            sb.Append("            height: 400px;");
            sb.Append("        }");
            sb.Append("        .btn-primary {");
            sb.Append("            background-color: var(--primary);");
            sb.Append("            border-color: var(--primary);");
            sb.Append("        }");
            sb.Append("        .btn-primary:hover {");
            sb.Append("            background-color: var(--secondary);");
            sb.Append("            border-color: var(--secondary);");
            sb.Append("        }");
            sb.Append("        .table-primary {");
            sb.Append("            background-color: var(--primary) !important;");
            sb.Append("            color: white !important;");
            sb.Append("        }");
            sb.Append("        [data-bs-theme='dark'] .dashboard-card {");
            sb.Append("            background: rgba(33, 37, 41, 0.95);");
            sb.Append("            color: #fff;");
            sb.Append("        }");
            sb.Append("        .prof-table {");
            sb.Append("            width: 100%;");
            sb.Append("            border-collapse: separate;");
            sb.Append("            border-spacing: 0;");
            sb.Append("        }");
            sb.Append("        .prof-table thead th {");
            sb.Append("            background: var(--primary);");
            sb.Append("            color: #fff;");
            sb.Append("            padding: 15px;");
            sb.Append("            text-align: right;");
            sb.Append("            font-weight: 600;");
            sb.Append("        }");
            sb.Append("        .prof-table tbody td {");
            sb.Append("            padding: 12px;");
            sb.Append("            border-bottom: 1px solid #dee2e6;");
            sb.Append("            vertical-align: middle;");
            sb.Append("        }");
            sb.Append("        .prof-table tbody tr:hover {");
            sb.Append("            background-color: #f8f9fa;");
            sb.Append("        }");
            sb.Append("        .badge-critical { background-color: var(--danger); }");
            sb.Append("        .badge-warning { background-color: var(--warning); }");
            sb.Append("        .badge-safe { background-color: var(--success); }");
            sb.Append("    </style>");
            sb.Append("</head>");
            sb.Append("<body>");
            sb.Append("    <div class='container-fluid'>");
            sb.Append("        <div class='dashboard-card'>");
            sb.Append("            <div class='d-flex justify-content-between align-items-center mb-4'>");
            sb.Append($"                <h2 class='text-primary mb-0'><i class='bi bi-graph-up-arrow'></i> {title}</h2>");
            sb.Append("                <button onclick='toggleTheme()' class='btn btn-outline-secondary btn-sm'>");
            sb.Append("                    <i class='bi bi-moon-stars'></i>");
            sb.Append("                </button>");
            sb.Append("            </div>");
            sb.Append($"            {summaryBox}");
            sb.Append($"            {bodyContent}");
            sb.Append("        </div>");
            sb.Append("    </div>");
            sb.Append("    <script src='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js'></script>");
            sb.Append("    <script>");
            sb.Append("        function toggleTheme() {");
            sb.Append("const html = document.documentElement;");
            sb.Append("            const currentTheme = html.getAttribute('data-bs-theme');");
            sb.Append("            const newTheme = currentTheme === 'dark' ? 'light' : 'dark';");
            sb.Append("            html.setAttribute('data-bs-theme', newTheme);");
            sb.Append("            localStorage.setItem('theme', newTheme);");
            sb.Append("        }");
            sb.Append("        document.addEventListener('DOMContentLoaded', () => {");
            sb.Append("            const savedTheme = localStorage.getItem('theme') || 'light';");
            sb.Append("            document.documentElement.setAttribute('data-bs-theme', savedTheme);");
            sb.Append("        });");
            sb.Append("    </script>");
            sb.Append("</body>");
            sb.Append("</html>");
            return sb.ToString();
        }

     
        // 
        public static string GenerateStandaloneHtml(string title, string content)
        {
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
            --info: #2196f3;
        }}
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }}
        .container-custom {{
            background: rgba(255, 255, 255, 0.95);
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
            padding: 25px;
        }}
        [data-bs-theme='dark'] .container-custom {{
            background: rgba(33, 37, 41, 0.95);
            color: #fff;
        }}
        .chart-box {{
            margin-bottom: 30px;
            position: relative;
            height: 350px;
        }}
    </style>
</head>
<body>
    <div class='container-fluid'>
        <div class='container-custom'>
            <h2 class='text-primary text-center mb-4'><i class='bi bi-graph-up'></i> {title}</h2>
            {content}
        </div>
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
    </script>
</body>
</html>";
        }
    }
}