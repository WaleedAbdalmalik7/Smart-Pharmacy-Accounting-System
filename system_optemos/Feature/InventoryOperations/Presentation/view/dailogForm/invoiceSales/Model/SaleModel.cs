using System;
using CustomControls.RJControls;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Model
{
    internal class SaleModel
    {
        public class salesControls
        {
            public RJTextBox txt_invoceNumber { get; set; }
            public RJTextBox txt_ExchangeRate { get; set; }
            public RJTextBox TotalValue { get; set; }
            public RJTextBox TotalAfterDiscount { get; set; }
            public RJTextBox txt_Note { get; set; }
            public ComboBox Warehouse_group { get; set; }
            public ComboBox combo_Warehouse { get; set; }
            public ComboBox combo_Box { get; set; }
            public ComboBox combo_Selling_currency { get; set; }
            public ComboBox combo_customer { get; set; }
            public ComboBox combo_invoice_type { get; set; }
            public DateTimePicker dateTime_invocie_create { get; set; }
        }
    }
}
