using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.SalesReturns.SearchCustomerInvoice
{
    public partial class customerInvoiceSearch : Form
    {
        SearchCustomerInvoice_DB _SearchCustomerInvoice_DB = new SearchCustomerInvoice_DB();
        public string SelectedID { get; set; }
        public customerInvoiceSearch(string customerName)
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            Customer_Name.Text = customerName;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = _SearchCustomerInvoice_DB.GetSalesInvoicesByCustomer(customerName);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SelectedID = dataGridView1.Rows[e.RowIndex].Cells["InternalSequence"].Value?.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
