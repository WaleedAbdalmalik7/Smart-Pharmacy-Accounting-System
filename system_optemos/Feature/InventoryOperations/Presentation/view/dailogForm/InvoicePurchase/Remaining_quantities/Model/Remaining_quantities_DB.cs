using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Remaining_quantities.Model
{
    internal class Remaining_quantities_DB
    {
        public void SelectedData(DataGridView gridView)
        {
            using (var db = new DAL.dbDataContext())
            {
                var invoicesWithPendingQuantities = db.purchas_invoices
                    .Where(h => db.purchase_invioce_details
                        .Any(d => d.Purchase_invoice_ID == h.ID && d.QuantityNotArrive > 0))
                    .ToList();
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = invoicesWithPendingQuantities;
            }

        }
        //public void SelectedDetailsData(DataGridView gridView, int invoiceID)
        //{
        //    var db = new DAL.dbDataContext();

        //    var details = (from d in db.purchase_invioce_details
        //                   join item in db.Items on d.itemID equals item.ID

        //                   join unit in db.ItemUnits on item.ID equals unit.itemID into units
        //                   from u in units.DefaultIfEmpty()
        //                   where d.Purchase_invoice_ID == invoiceID && d.QuantityNotArrive > 0
        //                   select new
        //                   {
        //                       d.ID,
        //                       ItemCode = item.Code,
        //                       ItemName = item.Name,
        //                       UnitName = u.UnitName,
        //                       d.Quantity,
        //                       d.QuantityNotArrive,
        //                       d.UnitPrice,
        //                       d.ExpiryDate,
        //                       d.Bouns,

        //                       ArrivedQuantity = (d.Quantity + (d.Bouns ?? 0)) - d.QuantityNotArrive,
        //                       Total = d.UnitPrice * ((d.Quantity)),
        //                   }).ToList();
        //    gridView.AutoGenerateColumns = false;
        //    gridView.DataSource = details;
        //} 
        public void SelectedDetailsData(DataGridView gridView, int invoiceID)
        {
            var db = new DAL.dbDataContext();

            var details = (from d in db.purchase_invioce_details
                           join item in db.Items on d.itemID equals item.ID
                           join unit in db.ItemUnits on item.ID equals unit.itemID into units
                           from u in units.DefaultIfEmpty()
                           where d.Purchase_invoice_ID == invoiceID && d.QuantityNotArrive > 0
                           select new PurchaseDetailsVM
                           {
                               ID = d.ID,
                               ItemCode = item.Code,
                               ItemName = item.Name,
                               UnitName = u.UnitName,
                               Quantity = d.Quantity,
                               QuantityNotArrive = d.QuantityNotArrive,
                               UnitPrice = d.UnitPrice,
                               ExpiryDate = d.ExpiryDate,
                               Bouns = d.Bouns,
                               ArrivedQuantity = (d.Quantity + (d.Bouns ?? 0)) - d.QuantityNotArrive,
                               Total = d.UnitPrice * d.Quantity
                           }).ToList();

            gridView.AutoGenerateColumns = false;
            gridView.DataSource = details;
        }
        public void UpdatePendingQuantities(DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["ID1"].Value != null)
                    {
                        int detailID = Convert.ToInt32(row.Cells["ID1"].Value);
                        var detail = db.purchase_invioce_details.SingleOrDefault(x => x.ID == detailID);

                        if (detail != null)
                        {
                            int newPendingQty;
                            string cellValue = row.Cells["QuantityNotArrive"].Value?.ToString();

                            if (int.TryParse(cellValue, out newPendingQty))
                            {
                         
                                detail.QuantityNotArrive = newPendingQty;
                            }
                        }
                    }
                }

                try
                {
                    db.SubmitChanges();
                    new OkSave().ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
                }
            }
        }


        public void Save(DataGridView grid)
        {
                UpdatePendingQuantities(grid);
        }


    }

    internal class PurchaseDetailsVM
    {
        public int ID { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string UnitName { get; set; }
        public int? Quantity { get; set; }
        public int? QuantityNotArrive { get; set; }
        public int? UnitPrice { get; set; }
        public string ExpiryDate { get; set; }
        public int? Bouns { get; set; }
        public int? ArrivedQuantity { get; set; }
        public int? Total { get; set; }
    }
}
