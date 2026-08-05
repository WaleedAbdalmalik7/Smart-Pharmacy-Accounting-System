using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.unitSearch
{
    internal class UnitSearch_DB
    {
        public void SelectedData(DataGridView gridView)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.UnitsTables;
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
          
                var db = new DAL.dbDataContext();
                var data = db.UnitsTables.Where(p =>
                                    p.UnitName.Contains(keyword)
                             )
                             .Select(p => new
                             {
                                 p.UnitName,
                                 p.UnitCode,
                             })
                             .ToList();

                gridView.AutoGenerateColumns = false;
                gridView.DataSource = data;
        }
    }
}
