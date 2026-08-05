using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.Report.view.dailogForm.customer.Model;

namespace system_optemos.Feature.Report.view.dailogForm.customer
{
    public partial class CustomerReportAcount : Form
    {
        CustomerReport_DB _CustomerReport_DB = new CustomerReport_DB();
        public CustomerReportAcount()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _CustomerReport_DB.SelectedComboBox(combo_Supplier);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            using (var db = new DAL.dbDataContext())
            {
                if (combo_Supplier.SelectedValue == null) return;
                int selectedID = Convert.ToInt32(combo_Supplier.SelectedValue);

               
                var customer = db.CustomerTables.FirstOrDefault(c => c.ID == selectedID);
                var pharma = db.Pharma_Infos.FirstOrDefault();

                if (customer == null || customer.AccountID == null)
                {
                    MessageBox.Show("عذراً، هذا العميل غير مرتبط بحساب في شجرة الحسابات.");
                    return;
                }

                int realAccountID = customer.AccountID.Value;

                // 3. الاستعلام عن حركات العميل من جدول القيود
                var query = (from jd in db.Journal_Details
                             join je in db.Journal_Entries on jd.EntryID equals je.ID
                             where jd.AccountID == realAccountID
                             orderby je.EntryDate
                             select new
                             {
                                 je.ReferenceID,
                                 je.EntryDate,
                                 je.Description,
                                 jd.Debit,
                                 jd.Credit
                             }).ToList();

                if (query.Count > 0)
                {
               
                    CustomerDS ds = new CustomerDS();
                    double runningBalance = 0;

                    foreach (var item in query)
                    {
                        
                        runningBalance += (double)(item.Debit ?? 0) - (double)(item.Credit ?? 0);

                        var newRow = ds.StatementTable.NewStatementTableRow();
                        newRow.Date = item.EntryDate ?? DateTime.Now;
                        newRow.DocumentNumber = item.ReferenceID ?? 0;
                        newRow.Statement = item.Description;
                        newRow.Debit = (double)(item.Debit ?? 0);
                        newRow.Credit = (double)(item.Credit ?? 0);
                        newRow.RunningBalance = runningBalance;

                        newRow.SupplierName = customer.Name;
                        newRow.SupplierCode = customer.ID.ToString();
                        newRow.PharmacyName = pharma?.PharmaName ?? "صيدلية الأمل";
                        newRow.PharmacyAddress = pharma?.Address ?? "";
                        newRow.PharmacyPhone = pharma?.Phone ?? "";

                        ds.StatementTable.AddStatementTableRow(newRow);
                    }

                    CustomerReport rpt = new CustomerReport(); 
                    rpt.SetDataSource(ds);
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.RefreshReport();
                }
                else
                {
                    MessageBox.Show("لا توجد حركات مسجلة لهذا العميل.");
                }
            }

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
