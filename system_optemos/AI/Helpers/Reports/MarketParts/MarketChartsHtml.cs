using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports.MarketParts
{
    public static class MarketChartsHtml
    {
        public static string Generate(string labelsData, string valuesData)
        {
            return @"
<div class='row g-4'>
    <div class='col-12'>
        <div class='card shadow-sm'>
            <div class='card-header bg-primary text-white'>
                <h5 class='mb-0'><i class='bi bi-bar-chart'></i> المبيعات حسب الصنف</h5>
            </div>
            <div class='card-body'>
                <div class='chart-box' style='height: 400px; position: relative;'>
                    <canvas id='mainChart'></canvas>
                </div>
            </div>
        </div>
    </div>
    <div class='col-12'>
        <div class='card shadow-sm'>
            <div class='card-header bg-success text-white'>
                <h5 class='mb-0'><i class='bi bi-pie-chart'></i> توزيع النسب المئوية</h5>
            </div>
            <div class='card-body'>
                <div class='chart-box' style='height: 400px; position: relative;'>
                    <canvas id='pieChart'></canvas>
                </div>
            </div>
        </div>
    </div>
</div>

<script>
    const labels = [" + labelsData + @"];
    const dataValues = [" + valuesData + @"];
    const total = dataValues.reduce((a, b) => a + b, 0);

    // المخطط الشريطي
    new Chart(document.getElementById('mainChart'), {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'إجمالي المبيعات',
                data: dataValues,
                backgroundColor: '#1a237e',
                borderColor: '#1a237e',
                borderWidth: 1,
                borderRadius: 5
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            indexAxis: 'y',
            plugins: {
                legend: { display: false }
            },
            scales: {
                x: { beginAtZero: true, grid: { color: '#e9ecef' } },
                y: { grid: { display: false } }
            }
        }
    });

    // المخطط الدائري
    new Chart(document.getElementById('pieChart'), {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [{
                data: dataValues,
                backgroundColor: ['#1a237e', '#4caf50', '#f44336', '#ff9800', '#2196f3', '#9c27b0', '#00bcd4'],
                borderWidth: 2,
                borderColor: '#fff'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: '60%',
            plugins: {
                legend: { position: 'right' },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            let value = context.raw;
                            let percentage = total > 0 ? ((value / total) * 100).toFixed(1) + '%' : '0%';
                            return context.label + ': ' + value.toLocaleString() + ' (' + percentage + ')';
                        }
                    }
                }
            }
        }
    });
</script>";
        }
    }
}