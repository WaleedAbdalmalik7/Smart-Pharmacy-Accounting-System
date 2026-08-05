using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports.ForecastParts
{
    public static class ForecastChartsHtml
    {
        public static string Generate(string dates, string pred, string low, string up,
            double totalPred, double totalUp, double totalLow)
        {
            return $@"
<div class='row g-2 mb-3'>
    <div class='col-12'>
        <div class='btn-group w-100' role='group'>
            <button type='button' class='btn btn-outline-primary active' onclick='showChart(1)'>
                <i class='bi bi-graph-up'></i> النطاق الزمني
            </button>
            <button type='button' class='btn btn-outline-primary' onclick='showChart(2)'>
                <i class='bi bi-arrow-up-right'></i> مسار التنبؤ
            </button>
            <button type='button' class='btn btn-outline-primary' onclick='showChart(3)'>
                <i class='bi bi-shield-exclamation'></i> الحدود
            </button>
            <button type='button' class='btn btn-outline-primary' onclick='showChart(4)'>
                <i class='bi bi-pie-chart'></i> التوزيع
            </button>
        </div>
    </div>
</div>

<div id='chartContainer1' class='chart-container' style='display:block'>
    <canvas id='ctx1'></canvas>
</div>
<div id='chartContainer2' class='chart-container' style='display:none'>
    <canvas id='ctx2'></canvas>
</div>
<div id='chartContainer3' class='chart-container' style='display:none'>
    <canvas id='ctx3'></canvas>
</div>
<div id='chartContainer4' class='chart-container' style='display:none; max-width: 600px; margin: 0 auto;'>
    <canvas id='ctx4'></canvas>
</div>

<script>
    const labels = [{dates}];
    const dataPred = [{pred}];
    const dataLow = [{low}];
    const dataUp = [{up}];
    const sumPred = {totalPred};
    const sumUp = {totalUp};
    const sumLow = {totalLow};

    // 1. المخطط الزمني الكامل
    new Chart(document.getElementById('ctx1'), {{
        type: 'line',
        data: {{
            labels: labels,
            datasets: [
                {{ label: 'التوقعات', data: dataPred, borderColor: '#1a237e', backgroundColor: 'rgba(26, 35, 126, 0.2)', borderWidth: 3, tension: 0.4, fill: true }},
                {{ label: 'الحد الأعلى', data: dataUp, borderColor: 'transparent', pointRadius: 0, fill: '-1' }},
                {{ label: 'الحد الأدنى', data: dataLow, borderColor: 'transparent', pointRadius: 0, fill: '-1' }}
            ]
        }},
        options: {{ responsive: true, maintainAspectRatio: false, scales: {{ y: {{ beginAtZero: true }} }} }}
    }});

    // 2. مخطط المسار (خطي بسيط)
    new Chart(document.getElementById('ctx2'), {{
        type: 'line',
        data: {{
            labels: labels,
            datasets: [
                {{ label: 'الكمية المتوقعة', data: dataPred, borderColor: '#4caf50', backgroundColor: '#fff', borderWidth: 4, tension: 0.4, pointBackgroundColor: '#4caf50', pointRadius: 4 }}
            ]
        }},
        options: {{ responsive: true, maintainAspectRatio: false, scales: {{ y: {{ beginAtZero: true }} }} }}
    }});

    // 3. مخطط الحدود (
    new Chart(document.getElementById('ctx3'), {{
        type: 'line',
        data: {{
            labels: labels,
            datasets: [
                {{ label: 'أفضل سيناريو', data: dataUp, borderColor: '#ff9800', borderDash: [5, 5], borderWidth: 2, tension: 0.4 }},
                {{ label: 'أسوأ سيناريو', data: dataLow, borderColor: '#f44336', borderDash: [5, 5], borderWidth: 2, tension: 0.4 }}
            ]
        }},
        options: {{ responsive: true, maintainAspectRatio: false, scales: {{ y: {{ beginAtZero: true }} }} }}
    }});

    // 4. المخطط الدائري (نسب الأحجام)
    new Chart(document.getElementById('ctx4'), {{
        type: 'pie',
        data: {{
            labels: ['التوقع المحافظ (الأدنى)', 'التوقع المعتدل', 'التوقع المثالي (الأعلى)'],
            datasets: [{{
                data: [sumLow, sumPred, sumUp],
                backgroundColor: ['#f44336', '#1a237e', '#4caf50'],
                borderWidth: 2
            }}]
        }},
        options: {{
            responsive: true,
            maintainAspectRatio: false,
            plugins: {{
                legend: {{ position: 'bottom' }},
                tooltip: {{ callbacks: {{ label: function(context) {{ return context.label + ': ' + context.raw.toLocaleString(); }} }} }}
            }}
        }}
    }});

    // دالة التبديل
    function showChart(n) {{
        for(let i = 1; i <= 4; i++) {{
            document.getElementById('chartContainer' + i).style.display = 'none';
        }}
        document.getElementById('chartContainer' + n).style.display = 'block';
        
        document.querySelectorAll('.btn-group .btn').forEach((btn, idx) => {{
            btn.classList.toggle('active', idx === n - 1);
        }});
    }}
</script>";
        }
    }
}