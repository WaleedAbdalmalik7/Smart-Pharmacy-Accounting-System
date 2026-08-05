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
using system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.Model;
using system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_voucher.Model;
using system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.CustomerSearch1;
using static system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.Model.model;

namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher
{
    public partial class payment_Reciot_voucher : Form
    {
        Payment_reciptvoucher_DB _Payment_reciptvoucher_DB = new Payment_reciptvoucher_DB();
        int _Payment_voucher_DB_ID=0;
        PaymenRecCptontrol controls;

        #region  Initialize
        public payment_Reciot_voucher()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            AllTextBox();
            _Payment_reciptvoucher_DB.New(controls);
            _Payment_reciptvoucher_DB.SelectedData(dataGridView1);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            ThemeApplier.AllButtons(PanelButton1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }
        #endregion

        #region GetData

        private void AllTextBox()
        {
            controls = new PaymenRecCptontrol
            {
                Code= txt_Code,
                PaymentType = combo_PaymentType,
                PaymentCurrency = combo_PaymentCurrency,
                ExchangeRate = txt_ExchangeRate,
                PaymentDate = dateTime_PaymentDate,
                PaymentBox = combo_PaymentBox,
                PaymentBranch = combo_PaymentBranch,
                SupplierNumber = txt_SupplierNumber,
                SupplierName = txt_SupplierName,
                PaymentAmount = txt_PaymentAmount,
                PaymentStatement = txt_PaymentStatement,
                PaymentNote = txt_PaymentNote,
            };
            var com = new PaymenRecCptontrol
            {
                PaymentCurrency= combo_PaymentCurrency,
                PaymentBox=combo_PaymentBox,
                PaymentBranch= combo_PaymentBranch,
            };
            _Payment_reciptvoucher_DB.SelectedComboBox(com);
        }

        #endregion

        #region Save / New
        private void btn_add_Click(object sender, EventArgs e)
        {
            _Payment_reciptvoucher_DB.New(controls);
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_SupplierNumber)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_PaymentAmount)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_PaymentStatement)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_ExchangeRate)) return;
            _Payment_reciptvoucher_DB.Save(controls);
            _Payment_reciptvoucher_DB.New(controls);
            _Payment_reciptvoucher_DB.SelectedData(dataGridView1);
        }

        #endregion

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _Payment_reciptvoucher_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _Payment_voucher_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _Payment_reciptvoucher_DB.SlectedFromDataGridView(_Payment_voucher_DB_ID, controls);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _Payment_reciptvoucher_DB.DeleteData();
            _Payment_reciptvoucher_DB.New(controls);
            _Payment_reciptvoucher_DB.SelectedData(dataGridView1);
        }
        private void txt_SupplierNumber_Enter(object sender, EventArgs e)
        {
            CustomerSearch frm = new CustomerSearch();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txt_SupplierNumber.Texts= frm.selectedCode;
                txt_SupplierName.Texts= frm.selectedName;
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
