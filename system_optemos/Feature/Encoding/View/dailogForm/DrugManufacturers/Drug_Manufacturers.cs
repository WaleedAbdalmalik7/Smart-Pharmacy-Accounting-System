using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave.ForAllTextBox;
using system_optemos.Core.Service.EnableControl;
using system_optemos.Feature.Encoding.View.dailogForm.DrugManufacturers.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.DrugManufacturers
{
    public partial class Drug_Manufacturers : Form
    {
        DrugManufacturers_DB _DrugManufacturers_DB=new DrugManufacturers_DB();
        int _DrugManufacturers_ID=0;
        public Drug_Manufacturers()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _DrugManufacturers_DB.New(
                txt_code,txt_ARName,
                txt_ForiginName,
                txt_phone,
                txt_mobile,
                txt_email,
                txt_DealType,
                combo_Contry,
                chek_Inactive
                );
            _DrugManufacturers_DB.SelectedData(dataGridView1, combo_Contry);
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

        private void Drug_Manufacturers_Load(object sender, EventArgs e)
        {

        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_code)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_ARName)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_email)) return;
            _DrugManufacturers_DB.Save(
                txt_code, txt_ARName,
                txt_ForiginName,
                txt_phone,
                txt_mobile,
                txt_email,
                txt_DealType,
                combo_Contry,
                chek_Inactive
                );
            _DrugManufacturers_DB.SelectedData(dataGridView1, combo_Contry);
            _DrugManufacturers_DB.New(txt_code, txt_ARName,txt_ForiginName, txt_phone,txt_mobile,txt_email,txt_DealType,combo_Contry,chek_Inactive);
            EnableControl.enabTextBox(true, txt_code, txt_ARName, txt_ForiginName, txt_phone, txt_mobile, txt_email, txt_DealType);
            EnableControl.enabComboBox(false, combo_Contry);
            EnableControl.enabButton(false, btn_Save, btn_Delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add);
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            _DrugManufacturers_DB.New(txt_code, txt_ARName,txt_ForiginName,txt_phone,txt_mobile,txt_email,txt_DealType,combo_Contry,chek_Inactive);
            EnableControl.enabTextBox(false, txt_code, txt_ARName, txt_ForiginName, txt_phone, txt_mobile, txt_email, txt_DealType);
            EnableControl.enabComboBox(true, combo_Contry);
            EnableControl.enabButton(true, btn_Save );
            EnableControl.enabButton(false, btn_Edite, btn_Add, btn_Delete);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _DrugManufacturers_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _DrugManufacturers_DB.SlectedFromDataGridView(_DrugManufacturers_ID, txt_code, txt_ARName, txt_ForiginName, txt_phone, txt_mobile, txt_email, txt_DealType, combo_Contry, chek_Inactive);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _DrugManufacturers_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            _DrugManufacturers_DB.DeleteData();
            _DrugManufacturers_DB.SelectedData(dataGridView1, combo_Contry);
            _DrugManufacturers_DB.New(txt_code, txt_ARName, txt_ForiginName, txt_phone, txt_mobile, txt_email, txt_DealType, combo_Contry, chek_Inactive);

            EnableControl.enabTextBox(true, txt_code, txt_ARName, txt_ForiginName, txt_phone, txt_mobile, txt_email, txt_DealType);
            EnableControl.enabComboBox(false, combo_Contry);
            EnableControl.enabButton(false, btn_Save, btn_Delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add);
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {
            EnableControl.enabTextBox(false, txt_code, txt_ARName, txt_ForiginName, txt_phone, txt_mobile, txt_email,txt_DealType);
            EnableControl.enabComboBox(true, combo_Contry);
            EnableControl.enabButton(true, btn_Save, btn_Delete);
            EnableControl.enabButton(false, btn_Edite, btn_Add);
        }
    }
}
