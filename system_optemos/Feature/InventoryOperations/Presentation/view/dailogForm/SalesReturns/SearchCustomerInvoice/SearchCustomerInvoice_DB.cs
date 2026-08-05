using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.SalesReturns.SearchCustomerInvoice
{
    internal class SearchCustomerInvoice_DB
    {
        public List<DAL.Sale_invoice> GetSalesInvoicesByCustomer(string customerName)
        {
            using (var db = new DAL.dbDataContext())
            {
                return db.Sale_invoices.Where(inv => inv.customerName == customerName).OrderByDescending(x => x.InvoiceDate).ToList();
            }
        }
    }
}
