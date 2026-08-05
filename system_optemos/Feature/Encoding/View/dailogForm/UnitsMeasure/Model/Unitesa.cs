
using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.Encoding.View.dailogForm.UnitsMeasure.Model
{
    public class Unitesa
    {
        DAL.UnitsTable _units;
        public void Save(
            RJTextBox txt_UnitCode,
            RJTextBox txt_UnitName,
            RJTextBox txt_UnitSymbol,
            ComboBox combo_UnitType
            )
        {
            var db = new DAL.dbDataContext();
            if (_units.ID == 0)
                db.UnitsTables.InsertOnSubmit(_units);
            else
                db.UnitsTables.Attach(_units);

            _units.UnitCode = txt_UnitCode.Texts;
            _units.UnitName = txt_UnitName.Texts;
            _units.UnitSymbol = txt_UnitSymbol.Texts;
            _units.UnitType = combo_UnitType.Text;

            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
           RJTextBox txt_UnitCode,
            RJTextBox txt_UnitName,
            RJTextBox txt_UnitSymbol,
            ComboBox combo_UnitType
            )
        {

            _units = new DAL.UnitsTable();
            txt_UnitCode.Texts = _units.UnitCode;
            txt_UnitName.Texts = _units.UnitName;
            txt_UnitSymbol.Texts = _units.UnitSymbol;
            combo_UnitType.Text = _units.UnitType;

        }

        public void SelectedData(DataGridView gridView, ComboBox _UserType)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.UnitsTables;

            var DataUserType = db.UnitsTables
               .Select(c => new { c.ID, c.UnitType })
               .ToList();
            _UserType.DataSource = DataUserType;
            _UserType.DisplayMember = "UserType";
            _UserType.ValueMember = "ID";
        }
        public void SlectedFromDataGridView(
            int id,
             RJTextBox txt_UnitCode,
            RJTextBox txt_UnitName,
            RJTextBox txt_UnitSymbol,
            ComboBox combo_UnitType
            )
        {
            var db = new DAL.dbDataContext();
            _units = db.UnitsTables.Where(s => s.ID == id).First();

            txt_UnitCode.Texts = _units.UnitCode;
            txt_UnitName.Texts = _units.UnitName;
            txt_UnitSymbol.Texts = _units.UnitSymbol;
            combo_UnitType.Text = _units.UnitType;

        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.UnitsTables.Where(p =>
                                p.UnitName.Contains(keyword)
                         )
                         .Select(p => new
                         {
                             p.UnitCode,
                             p.UnitName,
                             p.UnitSymbol,
                             p.UnitType,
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
                db.UnitsTables.Attach(_units);
                db.UnitsTables.DeleteOnSubmit(_units);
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
