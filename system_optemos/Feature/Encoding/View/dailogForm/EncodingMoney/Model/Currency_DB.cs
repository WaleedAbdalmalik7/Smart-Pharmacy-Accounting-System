using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingMoney.Model
{
    internal class Currency_DB
    {
        DAL.Currency_tabel _Currency_tabel;

        public void Save(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox CurrencySymbol,
            ComboBox DecimalApproximation,
            ComboBox internationalCod,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            if (_Currency_tabel.ID == 0)
                db.Currency_tabels.InsertOnSubmit(_Currency_tabel);
            else
                db.Currency_tabels.Attach(_Currency_tabel);

            _Currency_tabel.CurrencyCode = Code.Texts;
            _Currency_tabel.NameAr = NameAR.Texts;
            _Currency_tabel.NameEn = NameEN.Texts;
            _Currency_tabel.CurrencySymbol = CurrencySymbol.Texts;
            _Currency_tabel.DecimalApproximation = DecimalApproximation.Text;
            _Currency_tabel.internationalCode = internationalCod.Text;
            _Currency_tabel.IsActive = checkBox.Checked;

            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox CurrencySymbol,
            ComboBox DecimalApproximation,
            ComboBox internationalCod,
            CheckBox checkBox
            )
        {
            _Currency_tabel = new DAL.Currency_tabel();

            Code.Texts= _Currency_tabel.CurrencyCode  ;
            NameAR.Texts= _Currency_tabel.NameAr;
            NameEN.Texts= _Currency_tabel.NameEn  ;
            CurrencySymbol.Texts= _Currency_tabel.CurrencySymbol  ;
            DecimalApproximation.Text= _Currency_tabel.DecimalApproximation ;
            internationalCod.Text= _Currency_tabel.internationalCode;
            checkBox.Checked= Convert.ToBoolean(_Currency_tabel.IsActive);
        }

        public void SelectedData(DataGridView gridView, ComboBox internationalCod,ComboBox DecimalApproximation)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.Currency_tabels;
            
            var DatainterNational = db.Currency_tabels
            .Select(c => new { c.ID, c.internationalCode })
            .ToList();

            internationalCod.DataSource = DatainterNational;
            internationalCod.DisplayMember = "internationalCode";
            internationalCod.ValueMember = "ID";
            
            var DataCountry = db.Currency_tabels
            .Select(c => new { c.ID, c.DecimalApproximation })
            .ToList();

            DecimalApproximation.DataSource = DataCountry;
            DecimalApproximation.DisplayMember = "DecimalApproximation";
            DecimalApproximation.ValueMember = "ID";
           
        }
        public void SlectedFromDataGridView(
            int id,
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            RJTextBox CurrencySymbol,
            ComboBox DecimalApproximation,
            ComboBox internationalCod,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            _Currency_tabel = db.Currency_tabels.Where(s => s.ID == id).First();

            Code.Texts = _Currency_tabel.CurrencyCode;
            NameAR.Texts = _Currency_tabel.NameAr;
            NameEN.Texts = _Currency_tabel.NameEn;
            CurrencySymbol.Texts = _Currency_tabel.CurrencySymbol;
            DecimalApproximation.Text = _Currency_tabel.DecimalApproximation;
            internationalCod.Text = _Currency_tabel.internationalCode;
            checkBox.Checked = Convert.ToBoolean(_Currency_tabel.IsActive);
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.Currency_tabels.Where(p =>
                                p.NameAr.Contains(keyword)
                         )
                         .Select(p => new
                         {
                             p.NameAr,
                             p.NameEn,
                             p.CurrencyCode,
                             p.internationalCode,
                             p.CurrencySymbol,
                             p.DecimalApproximation,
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
                db.Currency_tabels.Attach(_Currency_tabel);
                db.Currency_tabels.DeleteOnSubmit(_Currency_tabel);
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
