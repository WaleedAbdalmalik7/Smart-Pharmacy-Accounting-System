using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns.Model.Funaction
{
    internal class FunactionForReturnPuarchas
    {
        public void priceMlutQountity(DataGridViewCellEventArgs e, DataGridView grid, string price, string quntity, string total)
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
                row.Cells[total].Value = Math.Floor(qty * numprice);
            }
        } 
        public void PriceAfterBouns(DataGridViewCellEventArgs e, DataGridView grid, string price, string quntity, string total)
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
        public void TotalValueToTextBox(DataGridView grid, string column, RJTextBox txt)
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
