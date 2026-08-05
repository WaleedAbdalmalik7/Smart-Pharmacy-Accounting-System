using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.batch;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Model
{
    internal class functionSale
    {
        public void clearTextBox( params RJTextBox[] controls)
        {
            foreach (var ctrl in controls)
            {
                ctrl.Texts = "";
            }
        }
        public void AddItemToGrid(int itemID, DataGridView dataGridView1, sales_DB _sales_DB,
                            RJTextBox txt_Quantity, RJTextBox txt_unit, RJTextBox txt_sellingPrice,
                            RJTextBox txt_item_discount, RJTextBox txt_itemNumber, RJTextBox txt_itemName,
                            Label label_balance, Label label_qoutitywarning)
        {
            int qt = Convert.ToInt32(txt_Quantity.Texts);
            if (qt != 0)
            {
                SelectedBatch frm = new SelectedBatch(itemID);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    int rowIndex = dataGridView1.Rows.Add();
                    DataGridViewRow newRow = dataGridView1.Rows[rowIndex];

                    _sales_DB.getItemToDatagrid(itemID, newRow);

                    int qty = Convert.ToInt32(txt_Quantity.Texts);
                    int price = Convert.ToInt32(txt_sellingPrice.Texts);

                    newRow.Cells["Quantity"].Value = qty;
                    newRow.Cells["Unity"].Value = txt_unit.Texts;
                    newRow.Cells["price"].Value = price;
                    newRow.Cells["disCount"].Value = txt_item_discount.Texts;
                    newRow.Cells["ExpiryDate"].Value = frm.SelectedSaleExpirDate;
                    newRow.Cells["total"].Value = (qty * price).ToString();

                    clearTextBox(txt_Quantity, txt_unit, txt_sellingPrice, txt_item_discount, txt_itemNumber, txt_itemName);
                    label_balance.Text = "0";
                }
            }
            else
            {
                string mes = $"{label_qoutitywarning.Text} {txt_Quantity.Texts}";
                new falseMessage(mes).ShowDialog();
            }
        }
        public void MoveRowDataToControlsAndDelete(DataGridView dataGridView1, DataGridViewCellEventArgs e,
                                           RJTextBox txt_Quantity, RJTextBox txt_unit, RJTextBox txt_sellingPrice,
                                           RJTextBox txt_item_discount, RJTextBox txt_itemNumber, RJTextBox txt_itemName)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

     
                txt_itemNumber.Texts = selectedRow.Cells["code"].Value?.ToString() ?? "";
                txt_itemName.Texts = selectedRow.Cells["ItemName"].Value?.ToString() ?? "";
                txt_Quantity.Texts = selectedRow.Cells["Quantity"].Value?.ToString() ?? "0";
                txt_unit.Texts = selectedRow.Cells["Unity"].Value?.ToString() ?? "";
                txt_sellingPrice.Texts = selectedRow.Cells["price"].Value?.ToString() ?? "0";
                txt_item_discount.Texts = selectedRow.Cells["disCount"].Value?.ToString() ?? "0";

                dataGridView1.Rows.Remove(selectedRow);
             
            }
        }

        public void totalWithDisCount(RJTextBox txtTotal, RJTextBox txtDiscountPercent, RJTextBox txtResult)
        {
            decimal total = 0;
            decimal discountPercent = 0;

            decimal.TryParse(txtTotal.Texts, out total);
            decimal.TryParse(txtDiscountPercent.Texts, out discountPercent);

            decimal discountValue = total * (discountPercent / 100m);
            decimal finalTotal = total - discountValue;

            txtResult.Texts = Math.Round(finalTotal).ToString();
        }
        public void TotalValue(DataGridView grid, string column, RJTextBox txt)
        {
            decimal sum = 0;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                if (decimal.TryParse(row.Cells[column].Value?.ToString(), out decimal value))
                {
                    sum += value;
                }
            }
            txt.Texts = sum.ToString();
        }
    }
}
