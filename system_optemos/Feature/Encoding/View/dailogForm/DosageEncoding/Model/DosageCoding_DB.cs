using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.Encoding.View.dailogForm.DosageEncoding.Model
{
    internal class DosageCoding_DB
    {

        DAL.PharmaceuticalForm_table _PharmaceuticalForm;

        public void Save(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox Note,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            if (_PharmaceuticalForm.ID == 0)
                db.PharmaceuticalForm_tables.InsertOnSubmit(_PharmaceuticalForm);
            else
                db.PharmaceuticalForm_tables.Attach(_PharmaceuticalForm);

            _PharmaceuticalForm.code = Code.Texts;
            _PharmaceuticalForm.NameAR = NameAR.Texts;
            _PharmaceuticalForm.NameEN = NameEN.Texts;
            _PharmaceuticalForm.Note = Note.Texts;
            _PharmaceuticalForm.IsActive = checkBox.Checked;

            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
             RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox Note,
            CheckBox checkBox
            )
        {
            _PharmaceuticalForm = new DAL.PharmaceuticalForm_table();

            Code.Texts = _PharmaceuticalForm.code;
            NameAR.Texts = _PharmaceuticalForm.NameAR;
            NameEN.Texts = _PharmaceuticalForm.NameEN;
            Note.Texts = _PharmaceuticalForm.Note;
            checkBox.Checked = Convert.ToBoolean(_PharmaceuticalForm.IsActive);
        }

        public void SelectedData(DataGridView gridView)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.PharmaceuticalForm_tables;

        }
        public void SlectedFromDataGridView(
            int id,
             RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox Note,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            _PharmaceuticalForm = db.PharmaceuticalForm_tables.Where(s => s.ID == id).First();

            Code.Texts = _PharmaceuticalForm.code;
            NameAR.Texts = _PharmaceuticalForm.NameAR;
            NameEN.Texts = _PharmaceuticalForm.NameAR;
            Note.Texts = _PharmaceuticalForm.Note;
            checkBox.Checked = Convert.ToBoolean(_PharmaceuticalForm.IsActive);
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.PharmaceuticalForm_tables.Where(p =>
                                p.NameAR.Contains(keyword)
                         )
                         .Select(p => new
                         {
                             p.NameAR,
                             p.NameEN,
                             p.code,
                             p.Note,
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
                db.PharmaceuticalForm_tables.Attach(_PharmaceuticalForm);
                db.PharmaceuticalForm_tables.DeleteOnSubmit(_PharmaceuticalForm);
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
