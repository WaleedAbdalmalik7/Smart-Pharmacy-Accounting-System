using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Modle
{
    internal class model
    {
        public class incoiveHeader
        {
            public RJTextBox InternalSequence { get; set; }
            public RJTextBox ExchangeRate { get; set; }
            public RJTextBox Note { get; set; }
            public RJTextBox referenceNumber { get; set; }
            public ComboBox invoiceType { get; set; }
            public DateTimePicker invceDate { get; set; }
            public ComboBox WharehouseGroup { get; set; }
            public ComboBox wharehouse { get; set; }
            public ComboBox Currency { get; set; }
            public ComboBox Supplier { get; set; }
            public ComboBox CreditAcount { get; set; }
            public RJTextBox TotalValue { get; set; }
            public RJTextBox TotalAfterDiscount { get; set; }
        }
        public class invoiceDetail
        {
            public string ItemCode { get; set; }
            public string Quantity { get;set; }
            public string Unit { get; set; }
            public string Bouns { get; set; }
            public string QuantityNotArrive { get; set; }
            public string UnitPrice { get; set; }
            public string ExpiryDate { get; set; }
            public string PriceAfterBouns { get; set; }
        }
        public class invoiceCombo
        {
            public  ComboBox WharehouseGroup { get; set; }
            public ComboBox wharehouse { get; set;}
            public ComboBox Currency { get; set;}
            public ComboBox Supplier { get; set;}
            public ComboBox CreditAcount { get; set;}
            
        }
    }
}
