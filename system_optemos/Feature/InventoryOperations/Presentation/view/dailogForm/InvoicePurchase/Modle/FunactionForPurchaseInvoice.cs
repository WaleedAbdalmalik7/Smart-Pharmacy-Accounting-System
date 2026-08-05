using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.ItemSearch;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm
{
    internal class FunactionForPurchaseInvoice
    {
      
        public void TotalValue(DataGridView grid,string column, RJTextBox txt)
        {
            decimal sum = 0;
            foreach(DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                if(decimal.TryParse(row.Cells[column].Value?.ToString(),out decimal value))
                {
                    sum +=value;
                }
            }
            txt.Texts= sum.ToString();
        } 
        public void priceMlutQountity(DataGridViewCellEventArgs e,DataGridView grid,string price,string quntity,string total)
        {
            
            if (e.RowIndex < 0) return;
            string currentColumnName = grid.Columns[e.ColumnIndex].Name;
            if (currentColumnName == quntity || currentColumnName == price)
            {
                var row = grid.Rows[e.RowIndex];

                decimal qty = 0;
                decimal numprice = 0;
                decimal.TryParse(row.Cells[quntity].Value?.ToString(), out qty);
                decimal.TryParse(row.Cells[price].Value?.ToString(), out numprice);
                row.Cells[total].Value = qty * numprice;
            }
        }
        public void JustNumber(DataGridViewEditingControlShowingEventArgs e,DataGridView grid,params string[] column)
        {
            string currentColumn = grid.CurrentCell.OwningColumn.Name;
            if (column.Contains(currentColumn))
            {
                TextBox tb=e.Control as TextBox;
                if(tb != null)
                {
                    tb.KeyPress -= NumbersOnly;
                    tb.KeyPress += NumbersOnly;
                }
            }
        }
        private void NumbersOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
        }

        private decimal UnitPriceAfterBonus(int qty, int bonus, decimal unitPrice)
        {
            if (qty <= 0) return 0;

            decimal totalAmount = qty * unitPrice;
            int totalQty = qty + bonus;

            return totalAmount / totalQty;
        }
        public void upDatePriceAfterBonus(DataGridViewRow row, string qtyCol, string bonusCol, string priceCol,params string[] resultCol)
        {
            if (row == null || row.IsNewRow) return;
            int qty = 0;
            int bonus = 0;
            decimal price = 0;

            int.TryParse(row.Cells[qtyCol].Value?.ToString(), out qty);
            int.TryParse(row.Cells[bonusCol].Value?.ToString(), out bonus);
            decimal.TryParse(row.Cells[priceCol].Value?.ToString(), out price);

            decimal rawResult =UnitPriceAfterBonus(qty, bonus, price);
            int finalResult = Convert.ToInt32(Math.Round(rawResult));

            foreach (string colName in resultCol)
            {
                if (row.DataGridView.Columns.Contains(colName))
                {
                    row.Cells[colName].Value = finalResult;
                }
            }
        }
        public void upDatePriceAfterAddToSale(DataGridViewRow row, string percentCol, string priceMainCol, string highPriceCol)
        {
            if (row == null || row.IsNewRow) return;

            decimal GetOriginalPrice(string colName)
            {
                var cell = row.Cells[colName];
                if (cell.Tag == null)
                {
                    decimal.TryParse(cell.Value?.ToString(), out decimal currentVal);
                    cell.Tag = currentVal;
                }
                return (decimal)cell.Tag;
            }

            decimal.TryParse(row.Cells[percentCol].Value?.ToString(), out decimal percent);
            if (percent < 0) percent = 0;

            decimal originalMainPrice = GetOriginalPrice(priceMainCol);
            decimal originalHighPrice = GetOriginalPrice(highPriceCol);

            decimal factor = 1 + (percent / 100m);

            row.Cells[priceMainCol].Value = (originalMainPrice * factor).ToString("0.##");
            row.Cells[highPriceCol].Value = (originalHighPrice * factor).ToString("0.##");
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
        public void GetComboBoxTextToLabel(ComboBox com, Label txtLabel)
        {
            if (com.SelectedItem != null)
            {
                
                string comboText = com.GetItemText(com.SelectedItem);
                if (!string.IsNullOrEmpty(comboText) && !comboText.Contains("NameAr"))
                {
                    txtLabel.Text = com.Text;
                    return;
                }
            }
            else
            {
                txtLabel.Text = string.Empty;
            }
        }

    }
}
