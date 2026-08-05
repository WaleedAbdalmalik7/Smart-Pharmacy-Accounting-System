using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.Model;

namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.CustomerSearch1
{
    public partial class CustomerSearch : Form
    {
        customerSearch_DB _customerSearch_DB = new customerSearch_DB();
        public string selectedCode { get; set; }
        public string selectedName { get; set; }

        #region Initialize
        public CustomerSearch()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _customerSearch_DB.SelectedData(dataGridView1);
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
        #endregion

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _customerSearch_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];

            selectedCode = row.Cells["Code1"].Value?.ToString();
            selectedName = row.Cells["Name1"].Value?.ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
