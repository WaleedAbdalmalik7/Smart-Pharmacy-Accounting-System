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
//using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.InvoiceSearch;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Model;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.batch;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.SearchInvoice;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Model.SaleModel;

namespace system_optemos.NewFolder2
{
    public partial class invoiceSales : Form
    {
        sales_DB _sales_DB = new sales_DB();
        salesControls controls;
        functionSale _functionSale = new functionSale();

        #region  Initialize
        public invoiceSales()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            allText();
            _sales_DB.New(controls);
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

        #region AllText
        private void allText()
        {
            controls = new salesControls
            {
                txt_invoceNumber= txt_invoceNumber,
                txt_ExchangeRate= txt_ExchangeRate,
                TotalValue= txt_TotalValue,
                TotalAfterDiscount= txt_TotalAfterDiscount,
                txt_Note= txt_Note,
                Warehouse_group=Combo_Warehouse_group,
                combo_Warehouse=combo_Warehouse,
                combo_Box=combo_Box,
                combo_Selling_currency=combo_Selling_currency,
                combo_customer=combo_customer,
                combo_invoice_type=combo_invoice_type,
                dateTime_invocie_create= dateTime_invocie_create,
            };
            _sales_DB.SelectedComboBox(controls);
        }
        #endregion

        int itemID;
        private void rjTextBox1_Enter(object sender, EventArgs e)
        {
            ItemSearch frm = new ItemSearch();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txt_itemNumber.Texts = frm.SelectedCode;
                txt_itemName.Texts = frm.SelectedItemName;
                txt_sellingPrice.Texts = frm.SelectedSalePrice;
                txt_unit.Texts = frm.SelectedUnitName;
               txt_Quantity.Texts = "0";
                txt_item_discount.Texts = "0";
                label_balance.Text = frm.SelectedBalance;
                itemID= frm.SelectedItemID;
            }
        }

        private void container3d3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txt_itemName__TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_add_to_grid_Click(object sender, EventArgs e)
        {
            _functionSale.AddItemToGrid(
                        itemID,
                        dataGridView1,
                        _sales_DB,
                        txt_Quantity,
                        txt_unit,
                        txt_sellingPrice,
                        txt_item_discount,
                        txt_itemNumber,
                        txt_itemName,
                        label_balance,
                        label_qoutitywarning
                        );
            _functionSale.TotalValue(dataGridView1, "total", txt_TotalValue);
            _functionSale.TotalValue(dataGridView1, "disCount", txt_discount);
            _functionSale.totalWithDisCount(txt_TotalValue, txt_discount, txt_TotalAfterDiscount);
           
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            _sales_DB.Save(controls,dataGridView1);
            _sales_DB.New(controls);
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            using (var frm = new SearchInvoice())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _sales_DB.GetInvoiceByNumber(frm.SelectedID, controls, dataGridView1);
                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            _functionSale.MoveRowDataToControlsAndDelete(
                dataGridView1,
                e,
                txt_Quantity,
                txt_unit,
                txt_sellingPrice,
                txt_item_discount,
                txt_itemNumber,
                txt_itemName
                );
            _functionSale.TotalValue(dataGridView1, "total", txt_TotalValue);
            _functionSale.TotalValue(dataGridView1, "disCount", txt_discount);
            _functionSale.totalWithDisCount(txt_TotalValue, txt_discount, txt_TotalAfterDiscount);
        }
    }
}
