using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingItems.Model
{
    internal class ItemEncoding_DB
    {
        DAL.Item _item;
        DAL.ItemUnit _itemUnit;
        #region Controls
        private void MapControlsToItem(ItemControls controls)
        {
            _item.Code = controls.Code.Texts;
            _item.Name = controls.NameAR.Texts;
            _item.NameEn = controls.NameEN.Texts;
            _item.ScientificName = controls.ScientificName.Texts;
            _item.MinimumToOrder =Convert.ToInt32( controls.MinimumToOrder.Texts);
            _item.MaximumOrderLimit =Convert.ToInt32( controls.MaximumOrderLimit.Texts);

            _item.producingCompany = controls.producingCompany.Text;
            _item.PharmaceuticalGroup = controls.PharmaceuticalGroup.Text;
            _item.PharmaceuticalForm = controls.PharmaceuticalForm.Text;
            _item.PharmaceuticalPackaging = controls.PharmaceuticalPackaging.Text;
            _item.PharmacologicalStrength = controls.PharmacologicalStrength.Text;
            _item.Item_Column = controls.Item_Column.Text;
            _item.Item_Row = controls.Item_Row.Text;

            _item.IsActive = controls.IsActive.Checked;
            _item.IsServiceItem = controls.iSservice_item.Checked;
        }
        private void MapControlsToItemUnit(ItemControls controls)
        {
            _itemUnit.UnitName = controls.UnitName.Text;
            _itemUnit.BarCode = controls.BarCode.Texts;
            _itemUnit.Subunit = controls.Subunit.Text;
            _itemUnit.EachSub =Convert.ToInt32( controls.EachSub.Texts);
            _itemUnit.RetailUnit = controls.RetailUnit.Text;
            _itemUnit.EachRetailUnit =Convert.ToInt32( controls.EachRetailUnit.Texts);
            _itemUnit.PurchasingUnit =  controls.PurchasingUnit.Text;
            _itemUnit.SalesUnit =  controls.SalesUnit.Text;
            _itemUnit.itemPrcie =  Convert.ToInt32( controls.itemPrcie.Texts);
            _itemUnit.LowestSellingPrice =  Convert.ToInt32( controls.LowestSellingPrice.Texts);
            _itemUnit.HighestSellingPrice =  Convert.ToInt32( controls.HighestSellingPrice.Texts);
        }
        private void MapItemUnitToControls(ItemControls controls)
        {
            controls.UnitName.Text= _itemUnit.UnitName ;
            controls.BarCode.Texts= _itemUnit.BarCode  ;
            controls.Subunit.Text= _itemUnit.Subunit ;
            controls.EachSub.Texts= _itemUnit.EachSub.ToString();
            controls.RetailUnit.Text= _itemUnit.RetailUnit ;
            controls.EachRetailUnit.Texts=  _itemUnit.EachRetailUnit.ToString();
            controls.PurchasingUnit.Text= _itemUnit.PurchasingUnit ;
            controls.SalesUnit.Text=_itemUnit.SalesUnit;
            controls.itemPrcie.Texts= _itemUnit.itemPrcie.ToString();
            controls.LowestSellingPrice.Texts= _itemUnit.LowestSellingPrice.ToString();
            controls.HighestSellingPrice.Texts=_itemUnit.HighestSellingPrice.ToString();
        }
        private void MapItemToControls(ItemControls controls)
        {
            controls.Code.Texts = _item.Code.ToString();
            controls.NameAR.Texts = _item.Name;
            controls.NameEN.Texts = _item.NameEn;
            controls.ScientificName.Texts = _item.ScientificName;

            controls.MinimumToOrder.Texts = _item.MinimumToOrder.ToString();
            controls.MaximumOrderLimit.Texts = _item.MaximumOrderLimit.ToString();

            controls.producingCompany.Text = _item.producingCompany;
            controls.PharmaceuticalGroup.Text = _item.PharmaceuticalGroup;
            controls.PharmaceuticalForm.Text = _item.PharmaceuticalForm;
            controls.PharmaceuticalPackaging.Text = _item.PharmaceuticalPackaging;
            controls.PharmacologicalStrength.Text = _item.PharmacologicalStrength;
            controls.Item_Column.Text = _item.Item_Column;
            controls.Item_Row.Text = _item.Item_Row;

            controls.IsActive.Checked = Convert.ToBoolean(_item.IsActive);
            controls.iSservice_item.Checked = Convert.ToBoolean(_item.IsServiceItem);
        }
        #endregion
        public void Save(ItemControls controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                if (_item.ID == 0)
                {
                    db.Items.InsertOnSubmit(_item);
                    if (_item == null) return;
                }
                else
                {
                    _item = db.Items.Single(x => x.ID == _item.ID);
                }

                MapControlsToItem(controls);
                db.SubmitChanges();
                //==========================================================//
                var itemUnit = db.ItemUnits.SingleOrDefault(u => u.itemID == _item.ID);
                if (itemUnit == null)
                {
                    _itemUnit = new DAL.ItemUnit();
                    MapControlsToItemUnit(controls);
                    _itemUnit.itemID = _item.ID;
                    db.ItemUnits.InsertOnSubmit(_itemUnit);
                }
                else
                {
                    MapControlsToItemUnit(controls);
                }
             
                //==========================================================//
                db.SubmitChanges();
                new OkSave().ShowDialog();
            }
        }

        public bool checkIfItemisAvalible(RJTextBox NameItem, string _textname, RJTextBox textCode, string txtCode)
        {
            using (var db = new DAL.dbDataContext())
            {
                if (db.Items.Where(x => x.ID != _item.ID && x.Name.Trim() == NameItem.Texts.Trim()).Count() > 0)
                {
                    new falseMessage(_textname).ShowDialog();
                    return true;
                }
                if (db.Items.Where(x => x.ID != _item.ID && x.Code == textCode.Texts.Trim()).Count() > 0)
                {
                    new falseMessage(txtCode).ShowDialog();
                    return true;
                }
            }
            return false;
        }
        public void New(ItemControls controls)
        {
            _item = new DAL.Item { Code= GetMaxNumber()};
            _itemUnit = new DAL.ItemUnit{ BarCode= GetMaxNumber()};
            
            MapItemToControls(controls);
            MapItemUnitToControls(controls);
          
        }

        public void SelectedData(DataGridView gridView)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.Items;
        }

        public void SlectedFromDataGridView(int id, ItemControls controls)
        {
            var db = new DAL.dbDataContext();
            _item = db.Items.First(s => s.ID == id);

             _itemUnit = db.ItemUnits.FirstOrDefault(u => u.itemID == _item.ID);
            if (_itemUnit != null)
            {
                MapItemToControls(controls);
                MapItemUnitToControls(controls);
            }
        }

        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.Items.Where(p => p.Name.Contains(keyword))
                         .Select(p => new { p.Name, p.NameEn,p.Code,p.ID })
                         .ToList();

            gridView.AutoGenerateColumns = false;
            gridView.DataSource = data;
        }

        public void DeleteData()
        {
            bool result;
            using (DeleteForm _DeleteForm = new DeleteForm())
            {
                result = _DeleteForm.ShowDialog() == DialogResult.OK;
            }
            if (result)
            {
                var db = new DAL.dbDataContext();
                db.Items.Attach(_item);
                db.Items.DeleteOnSubmit(_item);
                db.SubmitChanges();
                new successfulDeleted().ShowDialog();
            }
        }

        public void SelectedComboBox(UnitSelectionControls units)
        {
            // تستخدم لاضافة الحوادث
            UnitComboBox(units.MainUnit);
            UnitComboBox(units.SubUnit);
            UnitComboBox(units.RetailUnit);
            UnitComboBox(units.PurchasingUnit);
            UnitComboBox(units.SalesUnit);
            UnitComboBox(units.PharmaceuticalPackaging);
            UnitComboBox(units.PharmacologicalStrength);

            using (var db = new DAL.dbDataContext())
            {
                // تربط مصدر البيانات 
                BindCombo(units.ProducingCompany, db.DrugManufacturers.Select(c => new { c.ID, Name = c.ARname }).ToList(), "Name", "ID");
                BindCombo(units.DrugGroup, db.DrugGroups.Select(c => new { c.ID, Name = c.NameAr }).ToList(), "Name", "ID");
                BindCombo(units.PharmaceuticalForm, db.PharmaceuticalForm_tables.Select(c => new { c.ID, Name = c.NameAR }).ToList(), "Name", "ID");

                BindCombo(units.Columns, db.ColumnRowTables.Where(p => p.TableType == true).Select(c => new { c.ID, c.name }).ToList(), "name", "ID");
                BindCombo(units.Row, db.ColumnRowTables.Where(p => p.TableType == false).Select(c => new { c.ID, c.name }).ToList(), "name", "ID");

                BindCombo(units.PharmaceuticalPackaging, db.Medicine_packages.Select(c => new { c.ID, c.ARname }).ToList(), "ARname", "ID");
                BindCombo(units.PharmacologicalStrength, db.Pharmaceutical_strengths.Select(c => new { c.ID, c.ARname }).ToList(), "ARname", "ID");
            }
        }

        private void BindCombo(ComboBox combo, object dataSource, string displayMember, string valueMember)
        {
            combo.DataSource = dataSource;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }
        private void UnitComboBox(ComboBox combo)
        {
            using (var db = new DAL.dbDataContext())
            {
                var UnitNames = db.UnitsTables.Select(c => new { c.ID, c.UnitName }).ToList();
                BindCombo(combo, UnitNames, "UnitName", "ID");
            }
        }
       private string GetMaxNumber()
        {
            string maxcode;
            using(var db = new DAL.dbDataContext())
            {
                maxcode = db.Items.Select(x => x.Code).Max();
            }
            return GetNextNumberCode.GetNextNumber(maxcode, "0100001");
        }
     
    }
}
