using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.AI.Helpers.Reports
{
    public static class ExpiryRiskSection
    {
        public static string Generate(JToken lossData)
        {
            if (lossData?["details"] == null || !((JArray)lossData["details"]).HasValues) return "";

            StringBuilder rows = new StringBuilder();
            foreach (var item in lossData["details"])
            {
                double prob = item["probability"].Value<double>();
                double expected_loss = item["expected_loss"].Value<double>();
                if (expected_loss <= 0) continue;

                string barColor = prob > 0.8 ? "#d32f2f" : (prob > 0.5 ? "#f57c00" : "#4caf50");

                rows.Append("<tr>");
                rows.Append($"<td><strong>{item["item_name"]}</strong></td>");
                rows.Append($"<td class='text-end fw-bold'>{expected_loss:N0}</td>");
                rows.Append($"<td class='text-end text-danger'>{item["var_95"]:N0}</td>");
                rows.Append($"<td class='text-center'>{prob * 100:0}%</td>");
                rows.Append($"<td>");
                rows.Append($"<div class='progress' style='height: 10px;'>");
                rows.Append($"<div class='progress-bar' role='progressbar' style='width: {prob * 100}%; background-color: {barColor};' aria-valuenow='{prob * 100}' aria-valuemin='0' aria-valuemax='100'></div>");
                rows.Append($"</div>");
                rows.Append($"</td>");
                rows.Append("</tr>");
            }

            return $@"
        <div id='section-risk' class='report-section'>
            <div class='d-flex justify-content-between align-items-center mb-3'>
                <h4 class='text-warning mb-0'><i class='bi bi-shield-exclamation'></i> جدول المخاطر التفصيلي</h4>
                <button class='btn btn-warning export-btn btn-sm' onclick=""prepareAndPrint('risk')"">
                    <i class='bi bi-printer'></i> تصدير القسم
                </button>
            </div>
            <div class='table-responsive'>
                <table class='table table-hover prof-table'>
                    <thead class='table-dark'>
                        <tr>
                            <th>الدواء</th>
                            <th class='text-end'>خسارة متوقعة</th>
                            <th class='text-end'>أقصى خسارة (VaR 95%)</th>
                            <th class='text-center'>نسبة الخطر</th>
                            <th style='width: 20%;'>مستوى الخطورة</th>
                        </tr>
                    </thead>
                    <tbody>{rows}</tbody>
                </table>
            </div>
        </div>";
        }
    }
}