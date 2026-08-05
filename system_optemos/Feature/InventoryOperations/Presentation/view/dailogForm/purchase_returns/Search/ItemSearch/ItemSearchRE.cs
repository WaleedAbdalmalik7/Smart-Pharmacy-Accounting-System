using System;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns.Search.ItemSearch
{
    public partial class ItemSearchRE : Form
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


        searchItems_DB _searchItems_DB = new searchItems_DB();

        string _txt;
        public ItemSearchRE()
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

           Convert.ToInt32(row.Cells["Balance"].Value);
           Convert.ToInt32(row.Cells["MaxOrderQuantity"].Value);
            
           
                SelectedItemID = Convert.ToInt32(row.Cells["ID"].Value);
                SelectedCode = row.Cells["Code"].Value?.ToString();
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
    }
}