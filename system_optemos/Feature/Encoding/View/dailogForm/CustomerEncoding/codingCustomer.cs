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
using system_optemos.Core.Service.MakeTextBoxNumber;
using system_optemos.Feature.Encoding.View.dailogForm.CustomerEncoding.Model;
using static system_optemos.Feature.Encoding.View.dailogForm.CustomerEncoding.Model.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.CustomerEncoding
{
    public partial class codingCustomer : Form
    {
        customer_DB _customer_DB = new customer_DB();
        int _customer_DB_ID = 0;
        CustomerEncodingControl controls;
        #region Initialize
        public codingCustomer()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            MakeTextBoxNumber.SetNumbersOnly(txt_Debt_Ceiling);
            AllText();
            _customer_DB.New(controls);
            _customer_DB.SelectedData(dataGridView1);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            ThemeApplier.AllButtons(container3d3);
            ThemeApplier.ControlPanel(smoothGroupBox1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }
        #endregion

        #region AllText
        private void AllText()
        {
            controls = new CustomerEncodingControl
            {
                Code=txt_code,
                customerName=txt_Name,
                Debt_ceiling=txt_Debt_Ceiling,
                Mobile=txt_Mobile,
                phone=txt_phone,
                email=txt_email,
                address=txt_address,
                street=combo_street,
                Area=combo_Area,
                IsAvtive=check_IsActive
            };
        }
        #endregion

        #region Save / add / new / edit
        private void btn_add_Click(object sender, EventArgs e)
        {
            _customer_DB.New(controls);
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_Name)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_address)) return;
            _customer_DB.Save(controls);
            _customer_DB.New(controls);
            _customer_DB.SelectedData(dataGridView1);
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _customer_DB.DeleteData();
            _customer_DB.New(controls);
            _customer_DB.SelectedData(dataGridView1);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _customer_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }
        #endregion
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _customer_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _customer_DB.SlectedFromDataGridView(_customer_DB_ID, controls);

        }
      
    }
}
