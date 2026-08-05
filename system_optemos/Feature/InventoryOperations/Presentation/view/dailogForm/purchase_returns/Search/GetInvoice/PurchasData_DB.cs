using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.purchase_returns.GetInvoice
{
    internal class PurchasData_DB
    {
        public void GetInvoicesByItemCode(DataGridView gridView, int itemID)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data =
                    from DatieInvoice in db.purchase_invioce_details

                    join headerInvoice in db.purchas_invoices
                    on DatieInvoice.Purchase_invoice_ID equals headerInvoice.ID

                    join u in db.ItemUnits
                    on DatieInvoice.itemID equals u.itemID  

            where DatieInvoice.itemID == itemID

                    select new
                    {
                        ID = headerInvoice.ID,
                        invoiceNumber= headerInvoice.InternalSequence,
                        invoiceType = headerInvoice.invoiceType,
                        InvoiceDate = headerInvoice.InvoiceDate,
                        Quantity = DatieInvoice.Quantity,
                        Bonus = DatieInvoice.Bouns,
                        Unit = DatieInvoice.unit, 
                        UnitPrice = DatieInvoice.UnitPrice,
                        ExpiryDate = DatieInvoice.ExpiryDate,

                    };

                gridView.AutoGenerateColumns = false;
                gridView.DataSource = data.ToList();
            }
        }

    }
}
