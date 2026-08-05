using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Remaining_quantities.Model;

namespace system_optemos.NewFolder4
{
    public partial class Remaining_quantities : Form
    {
        Remaining_quantities_DB _Remaining_quantities_DB = new Remaining_quantities_DB();
        public Remaining_quantities()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _Remaining_quantities_DB.SelectedData(dataGridView1);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            
            ThemeApplier.ControlPanel(this);
   
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
            DataGrideViewTheme.DataGridViewColor(dataGridView2);
        }
        private void container3d1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Remaining_quantities_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                _Remaining_quantities_DB.SelectedDetailsData(dataGridView2, id);
            }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
             dataGridView2.EndEdit();
            _Remaining_quantities_DB.Save(dataGridView2);
            _Remaining_quantities_DB.SelectedData(dataGridView1);
           // dataGridView2.Rows.Clear();
        }
    }
}
