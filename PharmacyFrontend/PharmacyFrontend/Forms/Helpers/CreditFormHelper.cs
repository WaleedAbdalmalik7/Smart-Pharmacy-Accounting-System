using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyFrontend.Forms.Helpers
{
    public static class CreditFormHelper
    {
        public static void UpdateStatus(Label lblStatus, string text, Color color)
        {
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(new Action(() => UpdateStatus(lblStatus, text, color)));
                return;
            }
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }

        public static string ShowSavePdfDialog()
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveDialog.FileName = $"تقرير_مخاطر_العملاء_XGBoost_{DateTime.Now:yyyyMMdd}.pdf";

                return saveDialog.ShowDialog() == DialogResult.OK ? saveDialog.FileName : null;
            }
        }

        public static bool ConfirmRetrain()
        {
            return MessageBox.Show(
                "هل تريد بالتأكيد إعادة تدريب نموذج الذكاء الاصطناعي؟",
                "تأكيد إعادة التدريب",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowSuccess(string message)
        {
            MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}