using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.batch.model
{
    internal class selectedBatch_DB
    {
        public void selectedData(int itemID, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                var query = (from st in db.PH_Stocks
                             join pi in db.purchas_invoices
                                 on st.PurchaseInvoiceID equals pi.ID
                             join pd in db.purchase_invioce_details
                                 on new
                                 {
                                     PurchaseInvoiceID = st.PurchaseInvoiceID,
                                     ItemID = st.ItemID
                                 }
                                 equals new
                                 {
                                     PurchaseInvoiceID = pd.Purchase_invoice_ID,
                                     ItemID = pd.itemID
                                 }
                             where st.ItemID == itemID
                             orderby st.ExpiryDate
                             select new
                             {
                                 SupplierName = pi.supplier,
                                 ExpiryDate = st.ExpiryDate,
                                 Quantity = st.Quantity,
                                 price = pd.UnitPrice,
                                 unit = pd.unit,
                                 InvoiceNo = st.PurchaseInvoiceID
                             }).ToList();

                dgv.DataSource = null;
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = query;
            }
        }





    }
}
