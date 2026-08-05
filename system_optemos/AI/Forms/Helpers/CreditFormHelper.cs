//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Drawing;
//// هذا الكلاس يحتوي على دوال مساعدة لإدارة واجهة المستخدم في نموذج تحليل مخاطر تسديدات العملاء، مثل تحديث حالة التحليل، عرض حوار حفظ PDF، تأكيد إعادة التدريب، وعرض رسائل الخطأ والنجاح. تم تصميم هذه الدوال لتكون سهلة الاستخدام في أي مكان داخل النموذج لتحسين تجربة المستخدم.
//namespace system_optemos.AI.Forms.Helpers
//{
//    public static class CreditFormHelper
//    {
//        public static void UpdateStatus(Label lblStatus, string text, Color color)
//        {
//            // يتحقق مما إذا كان الاستدعاء يتم من خيط مختلف عن خيط واجهة المستخدم، وإذا كان الأمر كذلك، فإنه يستخدم Invoke لإعادة استدعاء الدالة على خيط واجهة المستخدم.
//            if (lblStatus.InvokeRequired)
//            {
//                // InvokeRequired: خاصية من نوع bool تعيد true إذا كان الاستدعاء يتم من خيط مختلف عن خيط واجهة المستخدم.
//                lblStatus.Invoke(new Action(() => UpdateStatus(lblStatus, text, color)));
//                return;
//            }
//            lblStatus.Text = text;
//            lblStatus.ForeColor = color;
//        }

//        public static string ShowSavePdfDialog()
//        {
//            using (SaveFileDialog saveDialog = new SaveFileDialog())
//            {
//                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
//                saveDialog.FileName = $"تقرير_بمخاطر_تسديدات_العملاء{DateTime.Now:yyyyMMdd}.pdf";

//                return saveDialog.ShowDialog() == DialogResult.OK ? saveDialog.FileName : null;
//            }
//        }

//        public static bool ConfirmRetrain()
//        {
//            return MessageBox.Show(
//                "هل تريد بالتأكيد إعادة تدريب نموذج الذكاء الاصطناعي؟",
//                "تأكيد إعادة التدريب",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question) == DialogResult.Yes;
//        }

//        public static void ShowError(string message)
//        {
//            MessageBox.Show(message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
//        }

//        public static void ShowSuccess(string message)
//        {
//            MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }
//    }
//}