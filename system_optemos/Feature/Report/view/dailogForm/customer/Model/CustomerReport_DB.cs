using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Report.view.dailogForm.customer.Model
{
    internal class CustomerReport_DB
    {
        #region ComboBox
        public void SelectedComboBox(ComboBox controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(controls, db.CustomerTables.Select(c => new { c.ID, c.Name }).ToList(), "Name", "ID");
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
