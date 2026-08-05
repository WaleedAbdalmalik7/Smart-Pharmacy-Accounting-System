using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.ItemSearch.model;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales
{
    public partial class ItemSearch : Form
    {
        public int SelectedItemID { get; set; }
        public string SelectedItemName { get; set; }
        public string SelectedCode { get; set; }
        public string SelectedUnitName { get; set; }
        public string SelectedSalePrice { get; set; }
        public string SelectedLowPrice { get; set; }
        public string SelectedHighPrice { get; set; }
        public string SelectedColumn { get; private set; }
        public string SelectedRow { get; private set; }
        public string SelectedBalance { get; private set; }


        searchItems_DB _searchItems_DB = new searchItems_DB();

        string _txt;
        public ItemSearch()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _searchItems_DB.SelectedData(dataGridView1);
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

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _searchItems_DB.SearchData(dataGridView1,txt_search.Texts.Trim());
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row=dataGridView1.Rows[e.RowIndex];

            int currentBalance = Convert.ToInt32(row.Cells["Balance"].Value);
            int maxOrderQuantity = Convert.ToInt32(row.Cells["MaxOrderQuantity"].Value);
            _txt = currentBalance.ToString();
            if (currentBalance != 0)
            {
                SelectedItemID = Convert.ToInt32(row.Cells["ID"].Value);
                SelectedCode = row.Cells["Code"].Value?.ToString();
                SelectedBalance = row.Cells["Balance"].Value?.ToString();
                SelectedItemName = row.Cells["Item_Name"].Value?.ToString();
                SelectedUnitName = row.Cells["Unit"].Value?.ToString();
                SelectedSalePrice = row.Cells["SalePrice"].Value?.ToString();
                SelectedLowPrice = row.Cells["lowPrice"].Value?.ToString();
                SelectedHighPrice = row.Cells["HighPrice"].Value?.ToString();
                SelectedColumn = row.Cells["Column"].Value?.ToString();
                SelectedRow = row.Cells["row"].Value?.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                string txt = $"{label_Message.Text}: {_txt}";
                new falseMessage(txt).ShowDialog();
            }
        }
    }
}