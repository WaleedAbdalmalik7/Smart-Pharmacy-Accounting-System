using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;

namespace system_optemos
{
    internal class Pharmaceutical_strength_DB
    {

        DAL.Pharmaceutical_strength _Pharmaceuticalstrength;

        public void Save(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            if (_Pharmaceuticalstrength.ID == 0)
                db.Pharmaceutical_strengths.InsertOnSubmit(_Pharmaceuticalstrength);
            else
                db.Pharmaceutical_strengths.Attach(_Pharmaceuticalstrength);

            _Pharmaceuticalstrength.Code = Code.Texts;
            _Pharmaceuticalstrength.ARname = NameAR.Texts;
            _Pharmaceuticalstrength.ENname = NameEN.Texts;
            _Pharmaceuticalstrength.IsActive = checkBox.Checked;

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
            _Pharmaceuticalstrength = new DAL.Pharmaceutical_strength {Code= GetMaxNumber() };
            Code.Texts = _Pharmaceuticalstrength.Code;
            NameAR.Texts = _Pharmaceuticalstrength.ARname;
            NameEN.Texts = _Pharmaceuticalstrength.ENname;

            checkBox.Checked = Convert.ToBoolean(_Pharmaceuticalstrength.IsActive);
        }

        public void SelectedData(DataGridView gridView)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.Pharmaceutical_strengths;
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
            _Pharmaceuticalstrength = db.Pharmaceutical_strengths.Where(s => s.ID == id).First();

            Code.Texts = _Pharmaceuticalstrength.Code;
            NameAR.Texts = _Pharmaceuticalstrength.ARname;
            NameEN.Texts = _Pharmaceuticalstrength.ENname;
            checkBox.Checked = Convert.ToBoolean(_Pharmaceuticalstrength.IsActive); ;
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.Medicine_packages.Where(p =>
                                p.ARname.Contains(keyword)
                         )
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
                db.Pharmaceutical_strengths.Attach(_Pharmaceuticalstrength);
                db.Pharmaceutical_strengths.DeleteOnSubmit(_Pharmaceuticalstrength);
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
                maxcode = db.Pharmaceutical_strengths.Select(x => x.Code).Max();
            }
            return GetNextNumberCode.GetNextNumber(maxcode, "101");
        }

    }
    }
