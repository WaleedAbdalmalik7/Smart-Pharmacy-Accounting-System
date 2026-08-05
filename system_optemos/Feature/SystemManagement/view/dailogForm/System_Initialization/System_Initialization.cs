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
using system_optemos.Feature.SystemManagement.view.dailogForm.System_Initialization.Model;

namespace system_optemos.Feature.SystemManagement.view.dailogForm.System_Initialization
{
    public partial class System_Initialization : Form
    {
        public System_Initialization()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
           // System_Initialization_DB.SelectData(txt_name, txt_FName, txt_phone, txt_Mobile, txt_Address, pictureBox1);
            System_Initialization_DB.SelectedData(dataGridView1);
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
        private void btn_ChooseImage_Click(object sender, EventArgs e)
        {
            AllFunaction.ChoseImage(pictureBox1,label_image);
        }

        private void btn_deleteImage_Click(object sender, EventArgs e)
        {
            AllFunaction.clearImage(pictureBox1);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            System_Initialization_DB.InsertUpDateData(txt_name,txt_FName,txt_phone,txt_Mobile,txt_Address,pictureBox1);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            System_Initialization_DB.SelectData(txt_name, txt_FName, txt_phone, txt_Mobile, txt_Address, pictureBox1);
        }
    }
    
}
