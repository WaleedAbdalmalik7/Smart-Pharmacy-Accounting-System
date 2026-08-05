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
using system_optemos.Feature.Encoding.View.dailogForm.UnitsMeasure.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.UnitsMeasure
{
    public partial class unitsMeasure : Form
    {
        Unitesa _Unitesa=new Unitesa();
        int unitId=0;
        public unitsMeasure()
        {
            InitializeComponent();
          
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _Unitesa.New(txt_UnitCode, txt_UnitName, txt_UnitSymbol, combo_UnitType);
            _Unitesa.SelectedData(dataGridView1, combo_UnitType);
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

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_UnitCode)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_UnitName)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_UnitSymbol)) return;
            _Unitesa.Save(txt_UnitCode, txt_UnitName, txt_UnitSymbol, combo_UnitType);
            _Unitesa.SelectedData(dataGridView1, combo_UnitType);
            _Unitesa.New(txt_UnitCode, txt_UnitName, txt_UnitSymbol, combo_UnitType);

            EnableControl.enabTextBox(true, txt_UnitCode, txt_UnitName, txt_UnitSymbol);
            EnableControl.enabComboBox(false, combo_UnitType);
            EnableControl.enabButton(false, btn_Save, btn_Delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add);
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            _Unitesa.New(txt_UnitCode, txt_UnitName, txt_UnitSymbol, combo_UnitType);

            EnableControl.enabTextBox(false, txt_UnitCode, txt_UnitName, txt_UnitSymbol);
            EnableControl.enabComboBox(true, combo_UnitType);
            EnableControl.enabButton(false, btn_Add, btn_Delete, btn_Edite);
            EnableControl.enabButton(true, btn_Save );
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            unitId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _Unitesa.SlectedFromDataGridView(unitId,txt_UnitCode,txt_UnitName,txt_UnitSymbol,combo_UnitType);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _Unitesa.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            _Unitesa.DeleteData();
            _Unitesa.SelectedData(dataGridView1, combo_UnitType);
            _Unitesa.New(txt_UnitCode, txt_UnitName, txt_UnitSymbol, combo_UnitType);

            EnableControl.enabTextBox(true, txt_UnitCode, txt_UnitName, txt_UnitSymbol);
            EnableControl.enabComboBox(false, combo_UnitType);
            EnableControl.enabButton(false, btn_Save, btn_Delete);
            EnableControl.enabButton(true, btn_Edite, btn_Add);
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {
            EnableControl.enabTextBox(false, txt_UnitCode, txt_UnitName, txt_UnitSymbol);
            EnableControl.enabComboBox(true, combo_UnitType);
            EnableControl.enabButton(true, btn_Save, btn_Delete);
            EnableControl.enabButton(false, btn_Edite, btn_Add);
        }
    }
}
