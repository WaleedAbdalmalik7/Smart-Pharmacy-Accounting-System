using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.ItemSearch;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.unitSearch;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm
{
    internal class FunctionForSearch
    {
        private void openSearchScreenForItems(DataGridView data)
        {
            ItemSearch _searchReuslt = new ItemSearch();
            if (_searchReuslt.ShowDialog() == DialogResult.OK)
            {
                addItem(_searchReuslt, data);
            }
        }
        private void addItem(ItemSearch _ItemSearch, DataGridView data)
        {
            if (data.CurrentRow == null) return;
            var row = data.CurrentRow;

            row.Cells["ItmNumber"].Value = _ItemSearch.SelectedCode;
            row.Cells["item_id"].Value = _ItemSearch.SelectedItemID;
            row.Cells["ItemName"].Value = _ItemSearch.SelectedItemName;
            row.Cells["price"].Value = _ItemSearch.SelectedSalePrice;
            row.Cells["unit"].Value = _ItemSearch.SelectedUnitName;
            row.Cells["lowSalePrice"].Value = _ItemSearch.SelectedLowPrice;
            row.Cells["highSalePrice"].Value = _ItemSearch.SelectedHighPrice;
            row.Cells["column"].Value = _ItemSearch.SelectedColumn;
            row.Cells["Row"].Value = _ItemSearch.SelectedRow;
        }
        public void openForItem(KeyEventArgs e, DataGridView grid, Keys shortcutKey, string targetColumnName)
        {
            if (e.KeyCode != shortcutKey) return;
            if (grid.CurrentCell == null) return;
            string currentColumnName = grid.Columns[grid.CurrentCell.ColumnIndex].Name;
            if (currentColumnName == targetColumnName)
            {
                openSearchScreenForItems(grid);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void openSearchScreenForUnit(DataGridView data)
        {
            unitSearch _searchReuslt = new unitSearch();
            if (_searchReuslt.ShowDialog() == DialogResult.OK)
            {
                addunit(_searchReuslt, data);
            }
        }
        private void addunit(unitSearch _unitSearch, DataGridView data)
        {
            if (data.CurrentRow == null) return;
            var row = data.CurrentRow;
            row.Cells["unit"].Value = _unitSearch.SelectedUnitName;
        }
        public void openForUnit(KeyEventArgs e, DataGridView grid, Keys shortcutKey, string targetColumnName)
        {
            if (e.KeyCode != shortcutKey) return;
            if (grid.CurrentCell == null) return;
            string currentColumnName = grid.Columns[grid.CurrentCell.ColumnIndex].Name;
            if (currentColumnName == targetColumnName)
            {
                openSearchScreenForUnit(grid);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
