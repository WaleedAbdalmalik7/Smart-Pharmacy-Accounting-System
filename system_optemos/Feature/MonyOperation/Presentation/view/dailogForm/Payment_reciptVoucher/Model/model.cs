using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.Model
{
    internal class model
    {
        public class PaymenRecCptontrol
        {
            public RJTextBox Code { get; set; }
            public ComboBox PaymentType { get; set; }
            public ComboBox PaymentCurrency { get; set; }
            public RJTextBox ExchangeRate { get; set; }
            public DateTimePicker PaymentDate { get; set; }
            public ComboBox PaymentBox { get; set; }
            public ComboBox PaymentBranch { get; set; }
            public RJTextBox SupplierNumber { get; set; }
            public RJTextBox SupplierName { get; set; }
            public RJTextBox PaymentAmount { get; set; }
            public RJTextBox PaymentStatement { get; set; }
            public RJTextBox PaymentNote { get; set; }

        }
    }
}
