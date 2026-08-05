using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.AI.Forms
{

    public partial class MainDashboard : Form
    {
        // قاموس لحفظ الواجهات المفتوحة لمنع تدميرها عند التنقل
        private Dictionary<Type, Form> _openForms = new Dictionary<Type, Form>();

        public MainDashboard()
        {
            InitializeComponent();
            ApplyThemeColors();
        }

        private void ApplyThemeColors()
        {
            Color primaryColor = Color.FromArgb(6, 0, 139);
            Color bgColor = Color.FromArgb(245, 246, 251);

            panelSidebar.BackColor = primaryColor;
            this.BackColor = bgColor;
            panelContent.BackColor = bgColor;
            welcomeCard.BackColor = Color.White;
        }

        private void btnForecast_Click(object sender, EventArgs e)
        {
            OpenForm<ForecastForm>();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            OpenForm<StockForm>();
        }

        private void btnExpiry_Click(object sender, EventArgs e)
        {
            OpenForm<ExpiryForm>();
        }

        private void btnEDA_Click(object sender, EventArgs e)
        {
            OpenForm<EDAForm>();
        }

        private void btnMarket_Click(object sender, EventArgs e)
        {
            OpenForm<MarketAnalysisForm>();
        }

        private void btnCredit_Click(object sender, EventArgs e)
        {
            OpenForm<CreditRiskForm>();
        }

        // دالة فتح الواجهات مع التخزين المؤقت (Caching)
        private void OpenForm<T>() where T : Form, new()
        {
            try
            {
                Type formType = typeof(T);
                Form childForm;

                // 1. التحقق مما إذا كانت الواجهة مفتوحة بالفعل في الذاكرة
                if (_openForms.ContainsKey(formType))
                {
                    childForm = _openForms[formType];
                    // إذا كانت مفتوحة، نعيد إظهارها فقط (ولا نعيد إنشائها)
                    // هذا يحافظ على البيانات والنتائج السابقة
                    if (!panelContent.Controls.Contains(childForm))
                    {
                        panelContent.Controls.Clear();
                        panelContent.Controls.Add(childForm);
                    }
                    childForm.Show();
                    childForm.BringToFront();
                }
                else
                {
                    // 2. إذا لم تكن مفتوحة، نقوم بإنشائها لأول مرة فقط
                    childForm = new T();

                    // تحويل النموذج لواجهة مدمجة
                    childForm.TopLevel = false;
                    childForm.FormBorderStyle = FormBorderStyle.None;
                    childForm.Dock = DockStyle.Fill;

                    // إضافة الحدث لمنع إغلاق التطبيق بالخطأ
                    childForm.FormClosing -= ChildForm_FormClosing;
                    childForm.FormClosing += ChildForm_FormClosing;

                    // إضافتها إلى الذاكرة والشاشة
                    _openForms.Add(formType, childForm);

                    panelContent.Controls.Clear();
                    panelContent.Controls.Add(childForm);

                    childForm.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح الواجهة: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // منع إغلاق النموذج المدمج وإخفاؤه بدلاً من ذلك
        private void ChildForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form form = sender as Form;
            if (form != null && _openForms.ContainsValue(form))
            {
                // نمنع الإغلاق ونقوم بالإخفاء
                e.Cancel = true;
                form.Hide();
            }
        }

        // عند إغلاق البرنامج الرئيسي، نقوم بتنظيف الذاكرة (Dispose)
        private void MainDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (var form in _openForms.Values)
            {
                if (form != null && !form.IsDisposed)
                {
                    form.FormClosing -= ChildForm_FormClosing;
                    form.Close();
                    form.Dispose();
                }
            }
            _openForms.Clear();
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {
            // لا نقوم بفتح أي واجهة تلقائياً، ننتظر اختيار المستخدم
            this.FormClosing += MainDashboard_FormClosing;
        }

        private void pnlSpacer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}