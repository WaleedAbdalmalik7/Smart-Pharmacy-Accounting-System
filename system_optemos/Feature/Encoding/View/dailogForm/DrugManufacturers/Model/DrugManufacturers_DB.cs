using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.Encoding.View.dailogForm.DrugManufacturers.Model
{
    internal class DrugManufacturers_DB
    {
       
            DAL.DrugManufacturer _Manufacturer;
           
            public void Save(
                RJTextBox Code,
                RJTextBox NameAR,
                RJTextBox NameEN,
                RJTextBox Phone,
                RJTextBox Mobile,
                RJTextBox email,
                RJTextBox DealType,
                ComboBox _Country,
                CheckBox checkBox
                )
            {
                var db = new DAL.dbDataContext();
                if (_Manufacturer.ID == 0)
                    db.DrugManufacturers.InsertOnSubmit(_Manufacturer);
                else
                    db.DrugManufacturers.Attach(_Manufacturer);

            _Manufacturer.Code = Code.Texts;
            _Manufacturer.ARname = NameAR.Texts;
            _Manufacturer.ENname = NameEN.Texts;
            _Manufacturer.phone = Phone.Texts;
            _Manufacturer.mobile = Mobile.Texts;
            _Manufacturer.Email = email.Texts;
            _Manufacturer.DealType = DealType.Texts;
            _Manufacturer.CountRy = _Country.Text;
            _Manufacturer.IsActive = checkBox.Checked;

                db.SubmitChanges();
                OkSave _OkSave = new OkSave();
                _OkSave.ShowDialog();
            }

            public void New(
              RJTextBox Code,
                RJTextBox NameAR,
                RJTextBox NameEN,
                RJTextBox Phone,
                RJTextBox Mobile,
                RJTextBox email,
                RJTextBox DealType,
                ComboBox _Country,
                CheckBox checkBox
                )
            {
            _Manufacturer = new DAL.DrugManufacturer();
            Code.Texts = _Manufacturer.Code;
            NameAR.Texts = _Manufacturer.ARname;
            NameEN.Texts = _Manufacturer.ENname;
            Phone.Texts = _Manufacturer.phone;
            Mobile.Texts = _Manufacturer.mobile;
            email.Texts = _Manufacturer.Email;
            DealType.Texts = _Manufacturer.DealType;
            _Country.Text = _Manufacturer.CountRy;
            checkBox.Checked = Convert.ToBoolean(_Manufacturer.IsActive);
            }

            public void SelectedData(DataGridView gridView, ComboBox _Country)
            {
                var db = new DAL.dbDataContext();
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = db.DrugManufacturers;

            var DataCountry = db.Country_Tables
              .Where(c => c.IsActive == false)
              .Select(c => new { c.ID, c.NameAr })
              .ToList();

            _Country.DataSource = DataCountry;
            _Country.DisplayMember = "NameAr";
            _Country.ValueMember = "ID";
        }
            public void SlectedFromDataGridView(
                int id,
                RJTextBox Code,
                RJTextBox NameAR,
                RJTextBox NameEN,
                RJTextBox Phone,
                RJTextBox Mobile,
                RJTextBox email,
                RJTextBox DealType,
                ComboBox _Country,
                CheckBox checkBox
                )
            {
                var db = new DAL.dbDataContext();
            _Manufacturer = db.DrugManufacturers.Where(s => s.ID == id).First();

            Code.Texts = _Manufacturer.Code;
            NameAR.Texts = _Manufacturer.ARname;
            NameEN.Texts = _Manufacturer.ENname;
            Phone.Texts = _Manufacturer.phone;
            Mobile.Texts = _Manufacturer.mobile;
            email.Texts = _Manufacturer.Email;
            DealType.Texts = _Manufacturer.DealType;
            _Country.Text = _Manufacturer.CountRy;
            checkBox.Checked = Convert.ToBoolean(_Manufacturer.IsActive); ;
            }
            public void SearchData(DataGridView gridView, string keyword)
            {
                var db = new DAL.dbDataContext();
                var data = db.DrugManufacturers.Where(p =>
                                    p.ARname.Contains(keyword)
                             )
                             .Select(p => new
                             {
                                 p.ARname,
                                 p.ENname,
                                 p.Code,
                                 p.mobile,
                                 p.phone,
                                 p.Email,
                                 p.DealType,
                                 p.CountRy,
                                 p.IsActive,
                             })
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
                    db.DrugManufacturers.Attach(_Manufacturer);
                    db.DrugManufacturers.DeleteOnSubmit(_Manufacturer);
                    db.SubmitChanges();
                    successfulDeleted _successfulDeleted = new successfulDeleted();
                    _successfulDeleted.ShowDialog();
                }
                else
                {

                }

            }
        }
}
