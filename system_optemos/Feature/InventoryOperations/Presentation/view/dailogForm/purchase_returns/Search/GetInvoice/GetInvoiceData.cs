using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.purchase_returns.GetInvoice;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns.Model.Funaction
{
    public partial class GetInvoiceData : Form
    {
        public string ItemCode { get; set; }
        PurchasData_DB _PurchasData_DB = new PurchasData_DB();
        public int SelectedID { get; set; }

        #region  Initialize
        public GetInvoiceData(int itemID)
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _PurchasData_DB.GetInvoicesByItemCode(dataGridView1, itemID);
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
        #endregion

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectedID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
