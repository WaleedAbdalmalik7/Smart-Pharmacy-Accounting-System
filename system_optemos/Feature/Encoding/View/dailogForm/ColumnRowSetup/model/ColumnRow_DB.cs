using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.Encoding.View.dailogForm.ColumnRowSetup.model
{
    internal class ColumnRow_DB
    {
        DAL.ColumnRowTable _ColumnRow;
        public void Save(

            RJTextBox name,
            RJTextBox number,
            string screenType
            )
        {

            var db = new DAL.dbDataContext();
            if (_ColumnRow.ID == 0)
                db.ColumnRowTables.InsertOnSubmit(_ColumnRow);
            else
                db.ColumnRowTables.Attach(_ColumnRow);

            _ColumnRow.name = name.Texts;
            _ColumnRow.number = number.Texts;
            switch (screenType)
            {
                case "Column":
                    _ColumnRow.TableType = true;
                    break;
                case "Row":
                    _ColumnRow.TableType = false;
                    break;
            }
            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
         RJTextBox name,
         RJTextBox number
            )
        {
            _ColumnRow = new DAL.ColumnRowTable();

            name.Texts = _ColumnRow.name;
            number.Texts = _ColumnRow.number;
        }

        public void SelectedData(DataGridView gridView, string screenType)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;

            bool tableTypeValue;

            switch (screenType)
            {
                case "Column":
                    tableTypeValue = true;
                    break;

                case "Row":
                    tableTypeValue = false;
                    break;
                default:
                    return;
            }
            var data = db.ColumnRowTables
                         .Where(x => x.TableType == tableTypeValue)
                         .ToList();
            gridView.DataSource = data;
        }
        public void SlectedFromDataGridView(
            int id,
          RJTextBox name,
         RJTextBox number,
           string screenType
            )
        {
            var db = new DAL.dbDataContext();
            bool tableType = screenType == "Column";

            _ColumnRow = db.ColumnRowTables
                           .FirstOrDefault(s => s.ID == id && s.TableType == tableType);

            if (_ColumnRow == null)
                return;

            name.Texts = _ColumnRow.name;
            number.Texts = _ColumnRow.number;
        }
        public void SearchData(DataGridView gridView, string keyword, string screenType)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;

            bool tableType = screenType == "Column";

            var data = db.ColumnRowTables
                         .Where(p =>
                                p.TableType == tableType &&
                                p.name.Contains(keyword)
                          )
                         .Select(p => new
                         {
                             p.name,
                             p.number,
                         })
                         .ToList();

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
                db.ColumnRowTables.Attach(_ColumnRow);
                db.ColumnRowTables.DeleteOnSubmit(_ColumnRow);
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
