using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.Encoding.View.dailogForm.DrugGroupEncoding.Model
{
    internal class DrugGroup_DB
    {

        DAL.DrugGroup _DrugGroup;

        public void Save(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,

            ComboBox GroupType,
            ComboBox GroupParent,

            DateTimePicker CreationDate,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            if (_DrugGroup.ID == 0)
                db.DrugGroups.InsertOnSubmit(_DrugGroup);
            else
                db.DrugGroups.Attach(_DrugGroup);

            _DrugGroup.Code = Code.Texts;
            _DrugGroup.NameAr = NameAR.Texts;
            _DrugGroup.NameEn = NameEN.Texts;

            _DrugGroup.GroupType = GroupType.Text;
            _DrugGroup.ParentGroup = GroupParent.Text;

            _DrugGroup.creationDate = CreationDate.Value;
            _DrugGroup.IsActive = checkBox.Checked;

            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,

            ComboBox GroupType,
            ComboBox GroupParent,

            DateTimePicker CreationDate,
            CheckBox checkBox
            )
        {
            _DrugGroup = new DAL.DrugGroup();

            Code.Texts = _DrugGroup.Code;
            NameAR.Texts = _DrugGroup.NameAr;
            NameEN.Texts = _DrugGroup.NameEn;

            GroupType.Text = _DrugGroup.GroupType;
            GroupParent.Text = _DrugGroup.ParentGroup;
            if(_DrugGroup.creationDate !=null)
            CreationDate.Value= _DrugGroup.creationDate.Value;
            checkBox.Checked = Convert.ToBoolean(_DrugGroup.IsActive);
        }

        public void SelectedData(DataGridView gridView, ComboBox GropType,ComboBox ParentGroup)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.DrugGroups;

            var DataGroupType = db.DrugGroups
              .Select(c => new { c.ID, c.GroupType })
              .ToList();

            GropType.DataSource = DataGroupType;
            GropType.DisplayMember = "GroupType";
            GropType.ValueMember = "ID";
            
            var dataParentGroup = db.DrugGroups
              .Select(c => new { c.ID, c.ParentGroup })
              .ToList();
            ParentGroup.DataSource = dataParentGroup;
            ParentGroup.DisplayMember = "ParentGroup";
            ParentGroup.ValueMember = "ID";
        }
        public void SlectedFromDataGridView(
            int id,
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,

            ComboBox GroupType,
            ComboBox GroupParent,

            DateTimePicker CreationDate,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            _DrugGroup = db.DrugGroups.Where(s => s.ID == id).First();

            Code.Texts = _DrugGroup.Code;
            NameAR.Texts = _DrugGroup.NameAr;
            NameEN.Texts = _DrugGroup.NameEn;

            GroupType.Text = _DrugGroup.GroupType;
            GroupParent.Text = _DrugGroup.ParentGroup;

            if (_DrugGroup.creationDate != null)
                CreationDate.Value = _DrugGroup.creationDate.Value;
            checkBox.Checked = Convert.ToBoolean(_DrugGroup.IsActive);
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.DrugGroups.Where(p =>
                                p.NameAr.Contains(keyword)
                         )
                         .Select(p => new
                         {
                             p.NameAr,
                             p.NameEn,
                             p.Code,
                             p.GroupType,
                             p.ParentGroup,
                             p.creationDate,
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
                db.DrugGroups.Attach(_DrugGroup);
                db.DrugGroups.DeleteOnSubmit(_DrugGroup);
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
