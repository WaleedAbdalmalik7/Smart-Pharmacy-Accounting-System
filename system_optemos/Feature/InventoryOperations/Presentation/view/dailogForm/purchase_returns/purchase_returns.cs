using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns.Model.Funaction;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns.Model;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.ruturn_model;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns.Search.ItemSearch;
using System;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns;

namespace system_optemos.NewFolder1
{
    public partial class purchase_returns : Form
    {
        private ruturn_incoiveHeader controls;
        purchase_returns_DB _purchase_returns_DB = new purchase_returns_DB();
        FunactionForReturnPuarchas funaction = new FunactionForReturnPuarchas();
      //  SearchpurchaseInvoice_DB _SearchpurchaseInvoice_DB = new SearchpurchaseInvoice_DB();
        int ItemID;

        #region intialize
        public purchase_returns()
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            Alltextbox();
            GetAllCombo();
            _purchase_returns_DB.New(controls);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            ThemeApplier.AllButtons(PanelButton1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }
        #endregion

        #region Search Data
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                if (dataGridView1.CurrentCell != null && dataGridView1.CurrentCell.OwningColumn.Name == "ItmNumber")
                {
                    using (var itemSearch = new ItemSearchRE())
                    {
                        if (itemSearch.ShowDialog() == DialogResult.OK)
                        {
                            ItemID = itemSearch.SelectedItemID;
                            OpenGetInvoiceData(itemSearch.SelectedItemID);
                        }
                    }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }
        }
        private void OpenGetInvoiceData(int itemID)
        {
            using (var getInv = new GetInvoiceData(itemID))
            {
                if (getInv.ShowDialog() == DialogResult.OK)
                {
                    _purchase_returns_DB.GetData(getInv.SelectedID, ItemID, controls, dataGridView1);
                }
            }
        }
        #endregion

        #region GetTExt
        private void GetAllCombo()
        {
            var com = new ruturn_incoiveHeader
            {
                WharehouseGroup = combo_wharehouseGroup,
                wharehouse = combo_wharehouse,
                Currency = combo_curruncy,
                Supplier = combo_Suplier,
                CreditAcount = combo_DebitAccount
            };
            _purchase_returns_DB.SelectedComboBox(com);

        }
        private void Alltextbox()
        {
            controls = new ruturn_incoiveHeader
            {
                InternalSequence = txt_internalSequence,
                ExchangeRate = txt_equivalent,
                invoiceType = combo_invoceType,
                Note = txt_note,
                referenceNumber = txt_internalSequence,
                invceDate = datePicker_invoiceDate,
                WharehouseGroup = combo_wharehouseGroup,
                wharehouse = combo_wharehouse,
                Currency = combo_curruncy,
                Supplier = combo_Suplier,
                CreditAcount = combo_DebitAccount,
                TotalValue = txt_total,
                TotalAfterDiscount = txt_value_afterDisCount
            };
        }
        #endregion

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Quantity" && e.RowIndex >= 0)
            {
                var currentRow = dataGridView1.Rows[e.RowIndex];

                _purchase_returns_DB.CalculateReturnWithBonus(currentRow, label_warring.Text, Label_Quntity.Text, label_Curunet.Text);
            }
            funaction.priceMlutQountity(e, dataGridView1, "price", "Quantity", "priceAfterBonus");
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            funaction.TotalValueToTextBox(dataGridView1, "priceAfterBonus", txt_total);
            funaction.TotalValueToTextBox(dataGridView1, "priceAfterBonus", txt_value_afterDisCount);

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            _purchase_returns_DB.Save(controls,dataGridView1);
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            using (var frm = new SearchInvoice())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _purchase_returns_DB.GetData(frm.SelectedID, controls, dataGridView1);
                }
            }
        }
    }
}
