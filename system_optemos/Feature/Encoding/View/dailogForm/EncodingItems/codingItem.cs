using CustomControls.RJControls;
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
using system_optemos.Core.dailogShow.ForSearch;
using system_optemos.Core.Service.EnableControl;
using system_optemos.Core.Service.MakeTextBoxNumber;
using system_optemos.Core.Service.ShowAllDailogWindow;
using system_optemos.Feature.Encoding.View.dailogForm.EncodingItems.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingItems
{
    public partial class codingItem : Form
    {
        ItemEncoding_DB _ItemEncoding_DB = new ItemEncoding_DB();
        int ItemEncoding_DB_ID = 0;
        private ItemControls controls;
        private string txtLabel;
        private string txtLabel_subunit;
      
        public codingItem()
        {
            InitializeComponent();
            ShowAllDailogWindow.RegisterFlowItemClick(this);
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            Alltextbox();
            getComboBox();
            maketextnumber();
            txtLabel = label_main_each.Text;
            txtLabel_subunit = label_subunit2row.Text;

         
            _ItemEncoding_DB.New(controls);
            _ItemEncoding_DB.SelectedData(dataGridView1);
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
        private void Alltextbox()
        {
            controls = new ItemControls
            {
                Code = txt_Code,
                NameAR = txt_nameAr,
                NameEN = txt_nameEn,
                ScientificName = txt_ScientificName,
                MinimumToOrder = txt_MinimumOrder,
                MaximumOrderLimit = txt_MaximumOrderLimit,

                BarCode = txt_barCode,
                UnitName = combo_Main_units,
                Subunit = combo_subunit,
                EachSub = txt_Each_Packet,
                RetailUnit = combo_Retail_unit,
                EachRetailUnit = txt_Each_bar,
                PurchasingUnit = combo_purchasing_unit,
                SalesUnit = combo_sales_unit,
                itemPrcie = txt_ItemPrice,
                LowestSellingPrice = txt_Lowest_Selling_Price,
                HighestSellingPrice = txt_Highest_selling_price,

                producingCompany = combo_producingCompany,
                PharmaceuticalGroup = combo_PharmaceuticalGroup,
                PharmaceuticalForm = combo_PharmaceuticalForm,
                PharmaceuticalPackaging = combo_PharmaceuticalPackaging,
                PharmacologicalStrength = combo_PharmacologicalStrength,
                Item_Column = combo_Column,
                Item_Row = combo_Row,

                IsActive = check_IsActive,
                iSservice_item = check_service_item
            };
        }
        private void button3d6_Click(object sender, EventArgs e)
        {
            edite_price edite = new edite_price();
            edite.ShowDialog();
        }

        private void button3d7_Click(object sender, EventArgs e)
        {
            adjusting_the_percentage_increase_insellings adjusting = new adjusting_the_percentage_increase_insellings();
            adjusting.ShowDialog();
        }
        private void comboBox5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                Fmr_Search _Fmr_Search = new Fmr_Search();
                _Fmr_Search.ShowDialog();
                e.Handled = true;
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_nameAr)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_nameEn)) return;
            if (_ItemEncoding_DB.checkIfItemisAvalible(txt_nameAr, label_exect_name.Text,txt_Code, label_code.Text)) { return; }

            _ItemEncoding_DB.Save(controls);
            _ItemEncoding_DB.SelectedData(dataGridView1);
            _ItemEncoding_DB.New(controls);

            enablecontrol(true,false,false,false,false,false,true,true);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _ItemEncoding_DB.New(controls);

            enablecontrol(false, true, true, false, true, false, false, false);


        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ItemEncoding_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _ItemEncoding_DB.SlectedFromDataGridView(ItemEncoding_DB_ID, controls);
        }
        private void getComboBox()
        {
            var com = new UnitSelectionControls
            {
                MainUnit = combo_Main_units,
                SubUnit = combo_subunit,
                RetailUnit = combo_Retail_unit,
                PurchasingUnit = combo_purchasing_unit,
                SalesUnit = combo_sales_unit,

                PharmaceuticalPackaging= combo_PharmaceuticalPackaging,
                PharmacologicalStrength = combo_PharmacologicalStrength,
                ProducingCompany = combo_producingCompany,
                DrugGroup = combo_PharmaceuticalGroup,
                PharmaceuticalForm = combo_PharmaceuticalForm,
                Columns = combo_Column,
                Row = combo_Row
            };
            _ItemEncoding_DB.SelectedComboBox(com);
        }
     

        private void combo_Main_units_SelectedIndexChanged(object sender, EventArgs e)
        {
            AllFunactionForitem.getTextForLeble(combo_Main_units,label_main_each,txtLabel);

        }

        private void combo_subunit_SelectedIndexChanged(object sender, EventArgs e)
        {
            AllFunactionForitem.getTextForLeble2(combo_subunit, label_subunit);
            AllFunactionForitem.getTextForLeble(combo_subunit, label_subunit2row, txtLabel_subunit);
        }

        private void combo_Retail_unit_SelectedIndexChanged(object sender, EventArgs e)
        {
            AllFunactionForitem.getTextForLeble2(combo_Retail_unit, label_Retail_unit);
        }

        private void label_subunit2row_Click(object sender, EventArgs e)
        {

        }

        private void maketextnumber()
        {
            MakeTextBoxNumber.SetNumbersOnly(
                txt_MinimumOrder,
                txt_MaximumOrderLimit,
                txt_ItemPrice,
                txt_pracent,
                txt_Lowest_Selling_Price,
                txt_Highest_selling_price,
                txt_Each_Packet,
                txt_Each_bar,
                txt_Code
                );
        }
     
        private void txt_Lowest_Selling_Price_Leave(object sender, EventArgs e)
        {
            AllFunactionForitem.saleprciadd(txt_pracent, txt_Lowest_Selling_Price);
          
        }

        private void txt_Highest_selling_price_Leave(object sender, EventArgs e)
        {
            AllFunactionForitem.saleprciadd(txt_pracent, txt_Highest_selling_price);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _ItemEncoding_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

       private void enablecontrol(
           bool txt,
           bool com,
           bool btnSave,
           bool delete,
           bool undo,
           bool print,
            bool btnEdite,
            bool add
           )
        {
            EnableControl.enabTextBox(txt,txt_Code,txt_nameAr,txt_nameEn,txt_ScientificName,txt_MinimumOrder,txt_MaximumOrderLimit,txt_barCode,txt_Each_Packet,txt_Each_bar,txt_ItemPrice,txt_Lowest_Selling_Price,txt_Highest_selling_price);
            EnableControl.enabComboBox(com,combo_Main_units,combo_subunit,combo_Retail_unit,combo_purchasing_unit,combo_sales_unit,combo_producingCompany,combo_PharmaceuticalGroup,combo_PharmaceuticalForm,combo_PharmaceuticalPackaging,combo_PharmacologicalStrength,combo_Column,combo_Row);

            EnableControl.enabButton(btnSave, btn_save);
            EnableControl.enabButton(delete, btn_delete);
            EnableControl.enabButton(undo, btn_undo);
            EnableControl.enabButton(btnEdite, btn_Edite);
            EnableControl.enabButton(add, btn_add);
        }

        private void btn_undo_Click(object sender, EventArgs e)
        {
            enablecontrol(true, false, false, false, false, false, true, true);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

        }
    }
}
