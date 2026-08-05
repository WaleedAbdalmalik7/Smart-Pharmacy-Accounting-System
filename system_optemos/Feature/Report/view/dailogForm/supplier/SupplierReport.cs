using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.Report.view.dailogForm.supplier.Model;

namespace system_optemos.Feature.Report.view.dailogForm.supplier
{
    public partial class SupplierReport : Form
    {
        SupplierReport_DB _SupplierReport_DB = new SupplierReport_DB();

        #region  Initialize
        public SupplierReport()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _SupplierReport_DB.SelectedComboBox(combo_Supplier);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
        }
        #endregion

        private void btn_save_Click(object sender, EventArgs e)
        {
            using (var db = new DAL.dbDataContext())
            {
                if (combo_Supplier.SelectedValue == null) return;
                int selectedID = Convert.ToInt32(combo_Supplier.SelectedValue);

                var supplier = db.SupplierTables.FirstOrDefault(s => s.ID == selectedID);
                var pharma = db.Pharma_Infos.FirstOrDefault(); 

                if (supplier == null) return;
                int realAccountID = supplier.AccountID.Value;

                var query = (from jd in db.Journal_Details
                             join je in db.Journal_Entries on jd.EntryID equals je.ID
                             where jd.AccountID == realAccountID
                             orderby je.EntryDate
                             select new { je.ReferenceID, je.EntryDate, je.Description, jd.Debit, jd.Credit }).ToList();

                if (query.Count > 0)
                {
                    SupplierDS ds = new SupplierDS();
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

                        newRow.SupplierName = supplier.Name;
                        newRow.SupplierCode = supplier.ID.ToString(); 
                        newRow.PharmacyName = pharma?.PharmaName ?? "صيدلية الأمل";
                        newRow.PharmacyAddress = pharma?.Address ?? "";
                        newRow.PharmacyPhone = pharma?.Phone ?? "";

                        ds.StatementTable.AddStatementTableRow(newRow);
                    }

                    SupplierReportAcounting rpt = new SupplierReportAcounting();
                    rpt.SetDataSource(ds);
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.RefreshReport();
                }
            }
        }

        private void container3d2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
