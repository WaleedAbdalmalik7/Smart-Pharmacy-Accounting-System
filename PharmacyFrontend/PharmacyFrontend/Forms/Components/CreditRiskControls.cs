using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyFrontend.Forms.Components
{
    public static class CreditRiskControls
    {
        public static Panel CreateHeaderPanel()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Top;
            panel.Height = 130;
            panel.BackColor = Color.FromArgb(26, 35, 126);
            return panel;
        }

        public static Label CreateTitleLabel()
        {
            var lbl = new Label();
            lbl.Text = "🤖 تقرير مخاطر العملاء - نموذج XGBoost الذكي";
            lbl.Location = new Point(20, 15);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            return lbl;
        }

        public static Label CreateStatusLabel()
        {
            var lbl = new Label();
            lbl.Name = "lblStatus";
            lbl.Text = "جاهز";
            lbl.Location = new Point(20, 45);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9F);
            lbl.ForeColor = Color.FromArgb(200, 200, 200);
            return lbl;
        }

        public static ComboBox CreateFilterCombo()
        {
            var cmb = new ComboBox();
            cmb.Items.AddRange(new object[] { "الكل", "موثوق", "تحذير", "عالي المخاطرة" });
            cmb.SelectedIndex = 0;
            cmb.Location = new Point(70, 72);
            cmb.Width = 120;
            cmb.BackColor = Color.White;
            return cmb;
        }

        public static ComboBox CreateSortCombo()
        {
            var cmb = new ComboBox();
            cmb.Items.AddRange(new object[] { "الأعلى ديناً", "الأعلى مخاطرة", "عدد الفواتير" });
            cmb.SelectedIndex = 1;
            cmb.Location = new Point(260, 72);
            cmb.Width = 140;
            cmb.BackColor = Color.White;
            return cmb;
        }

        public static Button CreateRunButton()
        {
            var btn = new Button();
            btn.Name = "btnRun";
            btn.Text = "🚀 تشغيل XGBoost";
            btn.Location = new Point(430, 70);
            btn.Width = 150;
            btn.Height = 35;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.FromArgb(76, 175, 80);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            return btn;
        }

        public static Button CreateExportButton()
        {
            var btn = new Button();
            btn.Text = "🖨️ PDF";
            btn.Location = new Point(600, 70);
            btn.Width = 100;
            btn.Height = 35;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.White;
            btn.ForeColor = Color.FromArgb(26, 35, 126);
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            return btn;
        }

        public static Button CreateMarketAnalysisButton()
        {
            var btn = new Button();
            btn.Text = "📊 التحليل السوقي →";
            btn.Location = new Point(720, 70);
            btn.Width = 150;
            btn.Height = 35;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.FromArgb(33, 150, 243);
            btn.ForeColor = Color.White;
            return btn;
        }

        public static Button CreateRetrainButton()
        {
            var btn = new Button();
            btn.Name = "btnRetrain";
            btn.Text = "🔄 إعادة تدريب";
            btn.Location = new Point(890, 70);
            btn.Width = 150;
            btn.Height = 35;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.OrangeRed;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            return btn;
        }

        public static Label CreateFilterLabel()
        {
            var lbl = new Label();
            lbl.Text = "تصفية:";
            lbl.Location = new Point(20, 75);
            lbl.ForeColor = Color.White;
            lbl.AutoSize = true;
            return lbl;
        }

        public static Label CreateSortLabel()
        {
            var lbl = new Label();
            lbl.Text = "ترتيب:";
            lbl.Location = new Point(210, 75);
            lbl.ForeColor = Color.White;
            lbl.AutoSize = true;
            return lbl;
        }
    }
}