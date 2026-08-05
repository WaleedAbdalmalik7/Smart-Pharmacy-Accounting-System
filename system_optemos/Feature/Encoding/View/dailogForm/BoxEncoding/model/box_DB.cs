using CustomControls.RJControls;
using System;
using System.Linq;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;
using static system_optemos.Feature.Encoding.View.dailogForm.BoxEncoding.model.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.BoxEncoding.model
{
    internal class box_DB
    {
        DAL.Drawer _Drawer;

        #region Mapping
        private void MapControlsToItem(boxControls controls)
        {
            _Drawer.Code = controls.Code.Texts;
            _Drawer.Name = controls.Name.Texts;
            _Drawer.AccountName = controls.AccountName.Text;
            _Drawer.branch = controls.branch.Text;
            _Drawer.Currency_Name = controls.Currency_Name.Text;
            _Drawer.IsActive = controls.IsActive.Checked;
        }
        private void MapControlsFromItem(boxControls controls)
        {
            controls.Code.Texts = _Drawer.Code;
            controls.Name.Texts = _Drawer.Name;
            controls.AccountName.Text = _Drawer.AccountName;
            controls.branch.Text = _Drawer.branch;
            controls.Currency_Name.Text = _Drawer.Currency_Name;
            controls.IsActive.Checked = Convert.ToBoolean(_Drawer.IsActive);
        }
        #endregion

        #region Save / New
        public void Save(boxControls controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                MapControlsToItem(controls);
                var parentAccount = GetOrCreateBoxesParentAccount(db);

                if (_Drawer.ID == 0)
                {
                    var boxAccount = CreateBoxAccount(
                        db,
                        parentAccount,
                        _Drawer.Name
                    );
                    _Drawer.AccountID = boxAccount.ID;
                    _Drawer.AccountName = boxAccount.Name;
                    db.Drawers.InsertOnSubmit(_Drawer);
                }
                else
                {
                    db.Drawers.Attach(_Drawer);
                }

                db.SubmitChanges();
            }

            new OkSave().ShowDialog();
        }
        public void New(boxControls controls)
        {
            _Drawer = new DAL.Drawer
            {
                Code = GetMaxNumberBox()
            };

            MapControlsFromItem(controls);
        }
        #endregion

        #region Grid / Search
        public void SelectedData(DataGridView gridView)
        {
            using (var db = new DAL.dbDataContext())
            {
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = db.Drawers.ToList();
            }
        }
        public void SlectedFromDataGridView(int id, boxControls controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                _Drawer = db.Drawers.First(d => d.ID == id);
                MapControlsFromItem(controls);
            }
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = db.Drawers
                    .Where(p => p.Name.Contains(keyword))
                    .Select(p => new
                    {
                        p.Code,
                        p.Name,
                        p.branch,
                        p.Currency_Name,
                        p.IsActive
                    })
                    .ToList();

                gridView.AutoGenerateColumns = false;
                gridView.DataSource = data;
            }
        }
        #endregion

        #region Delete
        public void DeleteData()
        {
            bool result;
            using (DeleteForm frm = new DeleteForm())
            {
                result = frm.ShowDialog() == DialogResult.OK;
            }

            if (!result) return;

            using (var db = new DAL.dbDataContext())
            {
                db.Drawers.Attach(_Drawer);
                db.Drawers.DeleteOnSubmit(_Drawer);
                db.SubmitChanges();
            }
            new successfulDeleted().ShowDialog();
        }
        #endregion

        #region Numbers
        private string GetMaxNumberBox()
        {
            using (var db = new DAL.dbDataContext())
            {
                var maxcode = db.Drawers.Select(x => x.Code).Max();
                return GetNextNumberCode.GetNextNumber(maxcode, "1201001");
            }
        }

        private string GetMaxNumberBoxParent()
        {
            using (var db = new DAL.dbDataContext())
            {
                var maxcode = db.Accounts.Select(x => x.AccountCode).Max();
                return GetNextNumberCode.GetNextNumber(maxcode, "1201");
            }
        }

        #endregion

        #region ComboBox
        public void SelectedComboBox(boxControls BoxControl)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(BoxControl.branch,
                    db.Pharma_Infos.Select(c => new { c.ID, c.PharmaName }).ToList(),
                    "PharmaName",
                    "ID");

                BindCombo(BoxControl.Currency_Name,
                    db.Currency_tabels.Select(c => new { c.ID, c.NameAr }).ToList(),
                    "NameAr",
                    "ID");
            }
        }
        private void BindCombo(ComboBox combo, object dataSource, string displayMember, string valueMember)
        {
            combo.DataSource = dataSource;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }
        #endregion

        #region Accounts
        private DAL.Account GetOrCreateBoxesParentAccount(DAL.dbDataContext db)
        {
            var parent = db.Accounts.FirstOrDefault(a => a.Name == "النقدية بالصناديق");

            if (parent == null)
            {
                parent = new DAL.Account
                {
                    Name = "النقدية بالصناديق",
                    AccountCode = GetMaxNumberBoxParent(),
                    ParentID = null,
                    IsActive = true
                };
                db.Accounts.InsertOnSubmit(parent);
                db.SubmitChanges();
            }
            return parent;
        }
        private DAL.Account CreateBoxAccount(
            DAL.dbDataContext db,
            DAL.Account parent,
            string boxName)
        {
            var account = new DAL.Account
            {
                Name = boxName,
                AccountCode = GetMaxNumberBox(),
                ParentID = parent.ID,
                IsActive = true
            };

            db.Accounts.InsertOnSubmit(account);
            db.SubmitChanges();
            return account;
        }
        #endregion
    }
}
