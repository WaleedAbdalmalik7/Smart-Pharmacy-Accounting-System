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
using system_optemos.Feature.Encoding.View.dailogForm.EncodingMoney.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingMoney
{
    public partial class coinsCoding : Form
    {
        Currency_DB _Currency = new Currency_DB();
        int _currency_ID = 0;
        public coinsCoding()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _Currency.New(txt_code,txt_nameAr,txt_nameEn,txt_symbol,combo_DecimalApproximation,comboInterNational,check_IsActive);
            _Currency.SelectedData(dataGridView1, comboInterNational, combo_DecimalApproximation);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);

        
            ThemeApplier.ControlPanel(smoothGroupBox1);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);



        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_code)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_nameAr)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_symbol)) return;
            _Currency.Save(txt_code, txt_nameAr, txt_nameEn, txt_symbol, combo_DecimalApproximation, comboInterNational, check_IsActive);
            _Currency.New(txt_code, txt_nameAr, txt_nameEn, txt_symbol, combo_DecimalApproximation, comboInterNational, check_IsActive);
            _Currency.SelectedData(dataGridView1, comboInterNational, combo_DecimalApproximation);

            EnableControl.enabTextBox(true, txt_code, txt_nameAr, txt_nameEn, txt_symbol);
            EnableControl.enabComboBox(false, combo_DecimalApproximation, comboInterNational);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add);
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            _Currency.New(txt_code, txt_nameAr, txt_nameEn, txt_symbol, combo_DecimalApproximation, comboInterNational, check_IsActive);

            EnableControl.enabTextBox(false, txt_code, txt_nameAr, txt_nameEn, txt_symbol);
            EnableControl.enabComboBox(true, combo_DecimalApproximation, comboInterNational);
            EnableControl.enabButton(true, btn_save);
            EnableControl.enabButton(false, btn_Edite, btn_Add, btn_delete);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _currency_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _Currency.SlectedFromDataGridView(_currency_ID, txt_code, txt_nameAr, txt_nameEn, txt_symbol, combo_DecimalApproximation, comboInterNational, check_IsActive);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _Currency.SearchData(dataGridView1,txt_search.Texts.Trim());
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _Currency.DeleteData();
            _Currency.New(txt_code, txt_nameAr, txt_nameEn, txt_symbol, combo_DecimalApproximation, comboInterNational, check_IsActive);
            _Currency.SelectedData(dataGridView1, comboInterNational, combo_DecimalApproximation);

            EnableControl.enabTextBox(true, txt_code, txt_nameAr, txt_nameEn, txt_symbol);
            EnableControl.enabComboBox(false, combo_DecimalApproximation, comboInterNational);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add);
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {
            EnableControl.enabTextBox(false, txt_code, txt_nameAr, txt_nameEn, txt_symbol);
            EnableControl.enabComboBox(true, combo_DecimalApproximation, comboInterNational);
            EnableControl.enabButton(true, btn_save, btn_delete);
            EnableControl.enabButton(false, btn_Edite, btn_Add);
        }
    }
}
