using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.InvoiceSearch.model;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.InvoiceSearch
{
    public partial class SearchInvoice : Form
    {
        SearchpurchaseInvoice_DB _SearchpurchaseInvoice_DB = new SearchpurchaseInvoice_DB();
        public int SelectedID { get;  set; }
        public SearchInvoice()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _SearchpurchaseInvoice_DB.SelectedData(dataGridView1);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_Search_Invice__TextChanged(object sender, EventArgs e)
        {
            _SearchpurchaseInvoice_DB.SearchDataInvoiceNumber(dataGridView1, txt_Search_Invice.Texts.Trim());
        }

        private void txt_search_supplier__TextChanged(object sender, EventArgs e)
        {
            _SearchpurchaseInvoice_DB.SearchDataInvoiceSupplier(dataGridView1, txt_search_supplier.Texts.Trim());
        }

        private void txt_Search_Invice_Enter(object sender, EventArgs e)
        {
            txt_search_supplier.Texts= string.Empty;
        }

        private void txt_search_supplier_Enter(object sender, EventArgs e)
        {
            txt_Search_Invice.Texts= string.Empty;
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SelectedID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
