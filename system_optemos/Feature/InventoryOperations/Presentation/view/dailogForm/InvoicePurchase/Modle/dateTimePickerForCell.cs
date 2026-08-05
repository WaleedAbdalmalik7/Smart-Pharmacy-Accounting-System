using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Modle
{
    internal class dateTimePickerForCell
    {
        private DateTimePicker dateTimePicker = new DateTimePicker();
        private DataGridView grid;
        public dateTimePickerForCell()
        {
            dateTimePicker.Format = DateTimePickerFormat.Short;
            dateTimePicker.Visible = false;
            dateTimePicker.CloseUp += DateTimePicker_CloseUp;
            dateTimePicker.TextChanged += DateTimePicker_TextChanged;
        }
        public void TakeDateForCell(DataGridViewCellEventArgs e, DataGridView dgv, int targetColumnIndex)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != targetColumnIndex) return;

            grid = dgv;

            if (!grid.Controls.Contains(dateTimePicker))
                grid.Controls.Add(dateTimePicker);

            Rectangle rect = grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);

            dateTimePicker.Size = new Size(rect.Width, rect.Height);
            dateTimePicker.Location = new Point(rect.X, rect.Y);
            dateTimePicker.Visible = true;

            if (grid.CurrentCell.Value != null)
                dateTimePicker.Text = grid.CurrentCell.Value.ToString();
        }
        private void DateTimePicker_TextChanged(object sender, EventArgs e)
        {
            if (grid?.CurrentCell != null)
                grid.CurrentCell.Value = dateTimePicker.Text;
        }

        private void DateTimePicker_CloseUp(object sender, EventArgs e)
        {
            dateTimePicker.Visible = false;
        }
    }
}
