using System;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave.ForAllTextBox;
using system_optemos.Core.Service.EnableControl;
using system_optemos.Core.Service.MakeTextBoxNumber;
using system_optemos.Core.Service.ShowAllDailogWindow;
using system_optemos.Feature.Encoding.View.dailogForm.EncodingItems.Model;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.InvoiceSearch;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Modle;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Modle.model;

namespace system_optemos.NewFolder1
{
    public partial class InvoicePurchase : Form
    {
        FunactionForPurchaseInvoice funaction = new FunactionForPurchaseInvoice();
        dateTimePickerForCell GetDateInCell = new dateTimePickerForCell();
        FunctionForSearch _FunctionForSearch = new FunctionForSearch();
        invoice_purchase_DB _invoice_purchase_DB = new invoice_purchase_DB();
        private incoiveHeader controls;
        #region Initialize
        public InvoicePurchase()
        {
            InitializeComponent();
            ShowAllDailogWindow.RegisterFlowItemClick(this);
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            GetAllCombo();
            Alltextbox();
            maketextnumber();
            _invoice_purchase_DB.New(controls);

        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.EdgPanel(sidePanel);
            ThemeApplier.EdgPanel(bottomPanel);
            ThemeApplier.ControlPanel(this);
            ThemeApplier.AllButtons(PanelButton1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }
        #endregion
        private void button3d5_Click(object sender, EventArgs e)
        {
            using (var frm = new SearchInvoice())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _invoice_purchase_DB.GetData(frm.SelectedID, controls, dataGridView1);
                }
            }
        }
        #region DataGridView Funaction
        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            funaction.priceMlutQountity(e, dataGridView1, "price", "Quantity", "Total");

            funaction.totalWithDisCount(txt_total, txt_discount, txt_value_afterDisCount);
            funaction.upDatePriceAfterAddToSale(dataGridView1.Rows[e.RowIndex], "precentAddPrice", "priceMainUnit", "highSalePrice");
        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            _FunctionForSearch.openForItem(e,dataGridView1,Keys.F5, "ItmNumber");
            _FunctionForSearch.openForUnit(e,dataGridView1,Keys.F5, "unit");
        }
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            funaction.TotalValue(dataGridView1, "Total", txt_total);
            funaction.TotalValue(dataGridView1, "discount", txt_discount);
            funaction.upDatePriceAfterBonus(dataGridView1.Rows[e.RowIndex],"Quantity","Bonus","price","priceAfterBonus", "priceMainUnit", "lowSalePrice");
        }
        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            funaction.JustNumber(e,dataGridView1, "Total", "Quantity", "Bonus", "QuantityNotArrived", "precentAddPrice", "priceMainUnit", "discount");
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GetDateInCell.TakeDateForCell(e,dataGridView1,8);
        }
    #endregion

        #region GetTExt
        private void GetAllCombo()
        {
            var com = new invoiceCombo
            {
                WharehouseGroup = combo_wharehouseGroup,
                wharehouse = combo_wharehouse,
                Currency = combo_curruncy,
                Supplier = combo_Suplier,
                CreditAcount = combo_CreditAcount
            };
        _invoice_purchase_DB.SelectedComboBox(com);

        }
        private void Alltextbox()
        {
            controls = new incoiveHeader
            {
                InternalSequence = txt_internalSequence,
                ExchangeRate = txt_equivalent,
                invoiceType = combo_invoceType,
                Note = txt_note,
                referenceNumber = txt_invoice_number,
                invceDate = datePicker_invoiceDate,
                WharehouseGroup = combo_wharehouseGroup,
                wharehouse = combo_wharehouse,
                Currency = combo_curruncy,
                Supplier = combo_Suplier,
                CreditAcount = combo_CreditAcount,
                TotalValue = txt_total,
                TotalAfterDiscount = txt_value_afterDisCount
            };
        }
        #endregion
        private void combo_curruncy_SelectedIndexChanged(object sender, EventArgs e)
        {
            funaction.GetComboBoxTextToLabel(combo_curruncy, label_money);
        }
        #region MakeNumber / enableControl
        private void maketextnumber()
        {
            MakeTextBoxNumber.SetNumbersOnly(txt_equivalent, txt_invoice_number, txt_percentage_price);
        }
        private void enablecontrol(bool txt, bool comb, bool btnSave, bool btnEdite, bool add, bool undo)
        {
            EnableControl.enabTextBox(txt, txt_equivalent, txt_invoice_number, txt_percentage_price, txt_note);
            EnableControl.enabComboBox(comb, combo_wharehouseGroup, combo_wharehouse, combo_curruncy, combo_invoceType, combo_Suplier, combo_CreditAcount);
            EnableControl.enabControl(comb, datePicker_invoiceDate, dataGridView1);
            EnableControl.enabButton(btnSave, btn_save);
            EnableControl.enabButton(btnEdite, btn_edit);
            EnableControl.enabButton(add, btn_add);
            EnableControl.enabButton(undo, btn_undo);
        }
        #endregion

        #region save / add / undo / 
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_invoice_number)) return;
            _invoice_purchase_DB.Save(controls, dataGridView1, label_item.Text, label_stock.Text, label_requre.Text, label_limt.Text, label_head.Text);
            _invoice_purchase_DB.New(controls);
            dataGridView1.ClearSelection();
            enablecontrol(true, false, false, true, true, false);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _invoice_purchase_DB.New(controls);
            enablecontrol(false, true, true, false, false, true);
        }
        private void btn_undo_Click(object sender, EventArgs e)
        {
            _invoice_purchase_DB.New(controls);
            enablecontrol(true, false, false, true, true, false);
        }
        #endregion
    }
}
