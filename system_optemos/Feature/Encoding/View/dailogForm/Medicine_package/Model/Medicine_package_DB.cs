using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.Service.MakeTextBoxNumber;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.NewFolder1
{
    internal class Medicine_package_DB
    {

        DAL.Medicine_package _Medicinepackages;

        public void Save(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            if (_Medicinepackages.ID == 0)
                db.Medicine_packages.InsertOnSubmit(_Medicinepackages);
            else
                db.Medicine_packages.Attach(_Medicinepackages);

            _Medicinepackages.Code = Code.Texts;
            _Medicinepackages.ARname = NameAR.Texts;
            _Medicinepackages.ENname = NameEN.Texts;
            _Medicinepackages.IsActive = checkBox.Checked;

            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
          RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,            
            CheckBox checkBox
            )
        {
            _Medicinepackages = new DAL.Medicine_package { Code= GetMaxNumber() };
            Code.Texts = _Medicinepackages.Code;
            NameAR.Texts = _Medicinepackages.ARname;
            NameEN.Texts = _Medicinepackages.ENname;
            checkBox.Checked = Convert.ToBoolean(_Medicinepackages.IsActive);
        }

        public void SelectedData(DataGridView gridView)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.Medicine_packages; 
        }
        public void SlectedFromDataGridView(
            int id,
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            _Medicinepackages = db.Medicine_packages.Where(s => s.ID == id).First();

            Code.Texts = _Medicinepackages.Code;
            NameAR.Texts = _Medicinepackages.ARname;
            NameEN.Texts = _Medicinepackages.ENname;
            checkBox.Checked = Convert.ToBoolean(_Medicinepackages.IsActive); ;
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.Medicine_packages.Where(p =>
                                p.ARname.Contains(keyword))
                         .Select(p => new
                         {
                             p.ARname,
                             p.ENname,
                             p.Code,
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
                db.Medicine_packages.Attach(_Medicinepackages);
                db.Medicine_packages.DeleteOnSubmit(_Medicinepackages);
                db.SubmitChanges();
                successfulDeleted _successfulDeleted = new successfulDeleted();
                _successfulDeleted.ShowDialog();
            }
            else
            {

            }
        }
        private string GetMaxNumber()
        {
            string maxcode;
            using (var db = new DAL.dbDataContext())
            {
                maxcode = db.Medicine_packages.Select(x => x.Code).Max();
            }
            return GetNextNumberCode.GetNextNumber(maxcode, "0101");
        }

    }
}
