using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.Model
{
    internal class customerSearch_DB
    {

        #region Grid / Search

        public void SelectedData(DataGridView gridView)
        {
            using (var db = new DAL.dbDataContext())
            {
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = db.CustomerTables.ToList();
            }
        }
        
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = db.CustomerTables
                    .Where(p => p.Name.Contains(keyword))
                    .Select(p => new
                    {
                        p.Name,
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
