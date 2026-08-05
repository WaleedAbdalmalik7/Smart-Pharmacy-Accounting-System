using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Report.view.dailogForm.supplier.Model
{
    internal class SupplierReport_DB
    {

        public class SupplierStatementViewModel
        {
            public int DocumentNumber { get; set; }
            public DateTime Date { get; set; }
            public string Statement { get; set; }
            public double Debit { get; set; }
            public double Credit { get; set; }
            public double RunningBalance { get; set; }
        }
        #region ComboBox
        public void SelectedComboBox(ComboBox controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(controls, db.SupplierTables.Select(c => new { c.ID, c.Name }).ToList(), "Name", "ID");
            }
        }
        private void BindCombo(ComboBox combo, object dataSource, string displayMember, string valueMember)
        {
            combo.DataSource = dataSource;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }
        #endregion
    }
}
