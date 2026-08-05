using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.SearchInvoice.Model;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.SearchInvoice
{
    public partial class SearchInvoice : Form
    {
        searchSaleInvoce _searchSaleInvoce = new searchSaleInvoce();
        public string SelectedID { get; set; }
        public SearchInvoice()
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _searchSaleInvoce.SelectedData(dataGridView1);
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

        private void txt_Search_Invice__TextChanged(object sender, EventArgs e)
        {
            _searchSaleInvoce.SearchDataInvoiceNumber(dataGridView1, txt_Search_Invice.Texts.Trim());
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
