using CustomControls.RJControls;
using System.Windows.Forms;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingItems.Model
{
    public class ItemControls
    {
        public RJTextBox Code { get; set; }
        public RJTextBox NameAR { get; set; }
        public RJTextBox NameEN { get; set; }
        public RJTextBox ScientificName { get; set; }
        public RJTextBox MinimumToOrder { get; set; }
        public RJTextBox MaximumOrderLimit { get; set; }

        public ComboBox UnitName { get; set; }
        public RJTextBox BarCode { get; set; }
        public ComboBox Subunit { get; set; }
        public RJTextBox EachSub { get; set; }
        public ComboBox RetailUnit { get; set; }
        public RJTextBox EachRetailUnit { get; set; }
        public ComboBox PurchasingUnit { get; set; }
        public ComboBox SalesUnit { get; set; }
        public RJTextBox itemPrcie { get; set; }
        public RJTextBox LowestSellingPrice { get; set; }
        public RJTextBox HighestSellingPrice { get; set; }


        public ComboBox producingCompany { get; set; }
        public ComboBox PharmaceuticalGroup { get; set; }
        public ComboBox PharmaceuticalForm { get; set; }
        public ComboBox PharmaceuticalPackaging { get; set; }
        public ComboBox PharmacologicalStrength { get; set; }
        public ComboBox Item_Column { get; set; }
        public ComboBox Item_Row { get; set; }
        public CheckBox IsActive { get; set; }
        public CheckBox iSservice_item { get; set; }
    }

    public class UnitSelectionControls
    {
        public ComboBox MainUnit { get; set; }
        public ComboBox SubUnit { get; set; }
        public ComboBox RetailUnit { get; set; }
        public ComboBox PurchasingUnit { get; set; }
        public ComboBox SalesUnit { get; set; }
        public ComboBox ProducingCompany { get; set; }
        public ComboBox DrugGroup { get; set; }
        public ComboBox PharmaceuticalForm { get; set; }
        public ComboBox PharmaceuticalPackaging { get; set; }
        public ComboBox PharmacologicalStrength { get; set; }
        public ComboBox Columns { get; set; }
        public ComboBox Row { get; set; }
    }
}
