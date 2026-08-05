using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.batch.model;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Search.batch
{
    public partial class SelectedBatch : Form
    {
        selectedBatch_DB _selectedBatch_DB = new selectedBatch_DB();
        public string SelectedSaleExpirDate { get; set; }
        public SelectedBatch(int itemID)
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _selectedBatch_DB.selectedData(itemID, dataGridView1);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            SelectedSaleExpirDate = row.Cells["ExpiryDate"].Value?.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
