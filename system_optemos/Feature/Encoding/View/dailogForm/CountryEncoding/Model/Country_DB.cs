using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.Encoding.View.dailogForm.CountryEncoding.Model
{
    internal class Country_DB
    {
        DAL.Country_Table _Country_Table;
        public void Save(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox txt_international_code,
            ComboBox CountryCurrency,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            if (_Country_Table.ID == 0)
                db.Country_Tables.InsertOnSubmit(_Country_Table);
            else
                db.Country_Tables.Attach(_Country_Table);

            _Country_Table.Code = Code.Texts;
            _Country_Table.NameAr = NameAR.Texts;
            _Country_Table.NameEn = NameEN.Texts;
            _Country_Table.InternationalCode = txt_international_code.Texts;
            _Country_Table.CountryCurrency = CountryCurrency.Text;
            _Country_Table.IsActive = checkBox.Checked;

            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox txt_international_code,
            ComboBox CountryCurrency,
            CheckBox checkBox
            )
        {
            _Country_Table = new DAL.Country_Table();
            Code.Texts = _Country_Table.Code;
            NameAR.Texts = _Country_Table.NameAr;
            NameEN.Texts = _Country_Table.NameEn;
            txt_international_code.Texts = _Country_Table.InternationalCode;
            CountryCurrency.Text = _Country_Table.CountryCurrency;
            checkBox.Checked = Convert.ToBoolean(_Country_Table.IsActive);
        }

        public void SelectedData(DataGridView gridView,ComboBox Cureency)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.Country_Tables;

            var DataCountry = db.Currency_tabels
           .Where(c => c.IsActive == false)
           .Select(c => new { c.ID, c.NameAr })
           .ToList();

            Cureency.DataSource = DataCountry;
            Cureency.DisplayMember = "NameAr";
            Cureency.ValueMember = "ID";
        }
        public void SlectedFromDataGridView(
            int id,
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox txt_international_code,
            ComboBox CountryCurrency,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            _Country_Table = db.Country_Tables.Where(s => s.ID == id).First();

            Code.Texts = _Country_Table.Code;
            NameAR.Texts = _Country_Table.NameAr;
            NameEN.Texts = _Country_Table.NameEn;
            txt_international_code.Texts = _Country_Table.InternationalCode;
            CountryCurrency.Text = _Country_Table.CountryCurrency;
            checkBox.Checked = Convert.ToBoolean(_Country_Table.IsActive);
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.Country_Tables.Where(p =>
                                p.NameAr.Contains(keyword)
                         )
                         .Select(p => new
                         {
                             p.NameAr,
                             p.NameEn,
                             p.Code,
                             p.InternationalCode,
                             p.CountryCurrency,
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
                db.Country_Tables.Attach(_Country_Table);
                db.Country_Tables.DeleteOnSubmit(_Country_Table);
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
