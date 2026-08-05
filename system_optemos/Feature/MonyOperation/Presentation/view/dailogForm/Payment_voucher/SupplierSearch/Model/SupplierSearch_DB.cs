using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_voucher.SupplierSearch.Model
{
    internal class SupplierSearch_DB
    {

        #region Grid / Search

        public void SelectedData(DataGridView gridView)
        {
            using (var db = new DAL.dbDataContext())
            {
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = db.SupplierTables.ToList();
            }
        }
        
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = db.SupplierTables
                    .Where(p => p.Name.Contains(keyword))
                    .Select(p => new
                    {
                        p.Name,
                        p.AcountTree,
                        p.Code
                    })
                    .ToList();

                gridView.AutoGenerateColumns = false;
                gridView.DataSource = data;
            }
        }

        #endregion
    }
}
