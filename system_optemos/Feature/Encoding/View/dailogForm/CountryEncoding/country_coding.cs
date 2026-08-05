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
using system_optemos.Feature.Encoding.View.dailogForm.CountryEncoding.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.CountryEncoding
{
    public partial class country_coding : Form
    {
        Country_DB _Country_DB = new Country_DB();
        int _Country_DB_ID=0;
        public country_coding()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _Country_DB.New(txt_code,txt_ARname,txt_ENname,txt_international_code, combo_Currency, check_IsActive);
            _Country_DB.SelectedData(dataGridView1, combo_Currency);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);

            ThemeApplier.AllButtons(PanelButton1);
            ThemeApplier.ControlPanel(smoothGroupBox1);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);



        }

        private void container3d1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void smoothGroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_code)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_ARname)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_ENname)) return;
            _Country_DB.Save(txt_code, txt_ARname, txt_ENname, txt_international_code, combo_Currency, check_IsActive);
            _Country_DB.SelectedData(dataGridView1, combo_Currency);
            _Country_DB.New(txt_code, txt_ARname, txt_ENname, txt_international_code, combo_Currency, check_IsActive);
           
            EnableControl.enabTextBox(true, txt_code, txt_ARname, txt_ENname, txt_international_code);
            EnableControl.enabComboBox(false, combo_Currency);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add);
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            _Country_DB.New(txt_code, txt_ARname, txt_ENname, txt_international_code, combo_Currency, check_IsActive);

            EnableControl.enabTextBox(false, txt_code, txt_ARname, txt_ENname, txt_international_code);
            EnableControl.enabComboBox(true, combo_Currency);
            EnableControl.enabButton(true, btn_save);
            EnableControl.enabButton(false, btn_Edite, btn_Add, btn_delete);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _Country_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _Country_DB.SlectedFromDataGridView(_Country_DB_ID, txt_code, txt_ARname, txt_ENname, txt_international_code, combo_Currency, check_IsActive);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _Country_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _Country_DB.DeleteData();
            _Country_DB.SelectedData(dataGridView1, combo_Currency);
            _Country_DB.New(txt_code, txt_ARname, txt_ENname, txt_international_code, combo_Currency, check_IsActive);

            EnableControl.enabTextBox(true, txt_code, txt_ARname, txt_ENname, txt_international_code);
            EnableControl.enabComboBox(false, combo_Currency);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add );
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {
            EnableControl.enabTextBox(false, txt_code, txt_ARname, txt_ENname, txt_international_code);
            EnableControl.enabComboBox(true, combo_Currency);
            EnableControl.enabButton(true, btn_save, btn_delete);
            EnableControl.enabButton(false, btn_Edite, btn_Add);
        }
    }
}
