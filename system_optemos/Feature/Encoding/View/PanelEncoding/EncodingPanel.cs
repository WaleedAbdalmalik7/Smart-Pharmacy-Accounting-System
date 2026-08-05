using System;
using System.Windows.Forms;
using system_optemos.Core.Service.ShowAllDailogWindow;

namespace system_optemos.view.PanelEncoding
{
    public partial class EncodingPanel : Form
    {
        public EncodingPanel()
        {
            InitializeComponent();
            
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            ShowAllDailogWindow.RegisterFlowItemClick(flowLayoutPanel1);
        }
        private void ApplyTheme()
        {
         ThemeApplier.ControlPanel(flowLayoutPanel1);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
    }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
     
        private void container3d28_Click(object sender, EventArgs e)
        {
            codSupplierGroupe codSupplier = new codSupplierGroupe();
            codSupplier.ShowDialog();
        }


        private void btnManufacturersEncoding_Click(object sender, EventArgs e)
        {
            //Drug_Manufacturers _Drug_Manufacturers = new Drug_Manufacturers();
            //_Drug_Manufacturers.ShowDialog();
        }

        private void btnCurrency_Click(object sender, EventArgs e)
        {
            //coinsCoding coinsCodin = new coinsCoding();
            //coinsCodin.ShowDialog();
        }

        private void btnEncodingSupplierGroups_Click(object sender, EventArgs e)
        {
            //codSupplierGroupe codSupplier = new codSupplierGroupe();
            //codSupplier.ShowDialog();
        }

        private void btnColumn_Click(object sender, EventArgs e)
        {
            //column_setup column_setup = new column_setup();
            //column_setup.ShowDialog();
        }

        private void btnRow_Click(object sender, EventArgs e)
        {
            //row_encode row_encode = new row_encode();
            //row_encode.ShowDialog();
        }

        private void btnItemEncoding_Click(object sender, EventArgs e)
        {
            //codingItem codingitem = new codingItem();
            //codingitem.Show();
        }

        private void btnSuplierFile_Click(object sender, EventArgs e)
        {
            //supplier_incoding _supplier = new supplier_incoding();
            //_supplier.ShowDialog();
        }

        private void btnCustomerFile_Click(object sender, EventArgs e)
        {
            //codingCustomer _coding = new codingCustomer();
            //_coding.Show();
        }

        private void btnWarehouseEncoding_Click(object sender, EventArgs e)
        {
            //Warehouse_Coding _Warehouse_Coding = new Warehouse_Coding();
            //_Warehouse_Coding.ShowDialog();
        }

        private void btnPharmaceuticalGroups_Click(object sender, EventArgs e)
        {
            //Drug_Group_Coding _Drug_Group_Coding = new Drug_Group_Coding();
            //_Drug_Group_Coding.ShowDialog();
        }

        private void btnActiveIngredients_Click(object sender, EventArgs e)
        {
            //EffectiveMaterials _effectiveMaterials = new EffectiveMaterials();
            //_effectiveMaterials.ShowDialog();
        }

        private void btnPharmaceuticalForm_Click(object sender, EventArgs e)
        {
            //dosageCoding _codingDos = new dosageCoding();
            //_codingDos.ShowDialog();
        }

        private void btnItemDiscounts_Click(object sender, EventArgs e)
        {
            //discountsItem _discounts = new discountsItem();
            //_discounts.ShowDialog();
        }

        private void btnItemSettings_Click(object sender, EventArgs e)
        {
            //stettingItems items = new stettingItems();
            //items.ShowDialog();
        }

        private void btnQuality_Click(object sender, EventArgs e)
        {
            //Quality_Encoding _Quality_Encoding = new Quality_Encoding();
            //_Quality_Encoding.Show();
        }

        private void btnBarcodeSettings_Click(object sender, EventArgs e)
        {
            //Barcode_Configuration _Barcode_Configuration = new Barcode_Configuration();

            //_Barcode_Configuration.Show();
        }

        private void btnUnitsOfMeasurement_Click(object sender, EventArgs e)
        {
            //unitsMeasure _units = new unitsMeasure();
            //_units.ShowDialog();
        }

        private void btnExpiredItemPeriods_Click(object sender, EventArgs e)
        {
            //Expiry_Period_Encoding _Expiry_Period_Encoding = new Expiry_Period_Encoding();

            //_Expiry_Period_Encoding.ShowDialog();
        }

        private void btnPreparingInventoryFiles_Click(object sender, EventArgs e)
        {
            //Coding_Inventory_File _codinginventory = new Coding_Inventory_File();
            //_codinginventory.ShowDialog();
        }

        private void btnChronicVarieties_Click(object sender, EventArgs e)
        {
            //codItemChronic _itemChronic = new codItemChronic();
            //_itemChronic.ShowDialog();
        }

        private void btnEncodingSupplierGrades_Click(object sender, EventArgs e)
        {
            //coding_degrees_supplier _Degrees_Supplier = new coding_degrees_supplier();
            //_Degrees_Supplier.ShowDialog();
        }

        private void btnReasonsForReturns_Click(object sender, EventArgs e)
        {
            //coding_Cause_theReturn _TheReturn = new coding_Cause_theReturn();
            //_TheReturn.ShowDialog();
        }

        private void btnEncodingCountries_Click(object sender, EventArgs e)
        {
            //country_coding _country_cod = new country_coding();
            //_country_cod.ShowDialog();
        }

       

        private void EncodingBox_Click(object sender, EventArgs e)
        {
            //coding_box _Box = new coding_box();
            //_Box.ShowDialog();
        }
        private void btnCostMaintenanceScreen_Click(object sender, EventArgs e)
        {

        }

        private void button3d2_Click(object sender, EventArgs e)
        {

        }
    }
}
