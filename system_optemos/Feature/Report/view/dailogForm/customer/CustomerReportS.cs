using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.Report.view.dailogForm.customer.Model;

namespace system_optemos.Feature.Report.view.dailogForm.customer
{
    public partial class CustomerReport : Form
    {
        CustomerReport_DB _CustomerReport_DB = new CustomerReport_DB();
        public CustomerReport()
        {
            InitializeComponent();
            _CustomerReport_DB.SelectedComboBox(combo_Supplier);
        }
    }
}
