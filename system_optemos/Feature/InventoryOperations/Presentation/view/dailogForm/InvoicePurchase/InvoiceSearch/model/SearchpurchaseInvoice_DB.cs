using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.InvoiceSearch.model
{
    internal class SearchpurchaseInvoice_DB
    {
        public void SelectedData(DataGridView gridView)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.purchas_invoices;
        
        }
        public void SearchDataInvoiceNumber(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.purchas_invoices.Where(p => p.InternalSequence.Contains(keyword))
                         .Select(p => new { p.InternalSequence, p.supplier, p.TotalValue, p.ID,p.InvoiceDate })
                         .ToList();

            gridView.AutoGenerateColumns = false;
            gridView.DataSource = data;
        } 
        public void SearchDataInvoiceSupplier(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.purchas_invoices.Where(p => p.supplier.Contains(keyword))
                         .Select(p => new { p.InternalSequence, p.supplier, p.TotalValue, p.ID,p.InvoiceDate })
                         .ToList();

            gridView.AutoGenerateColumns = false;
            gridView.DataSource = data;
        }
    }
}
