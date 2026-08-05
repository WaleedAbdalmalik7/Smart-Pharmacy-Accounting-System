using CustomControls.RJControls;
using System;
using System.Linq;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;
using static system_optemos.Feature.Encoding.View.dailogForm.Medicine_package.Model.model;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingSupplierFile.Model
{
    internal class Supplier_DB
    {
        DAL.SupplierTable _SupplierTable;

        #region Mapping

        private void MapControlsToItem(SuplierControls controls)
        {
            _SupplierTable.Code = controls.Code.Texts;
            _SupplierTable.Name = controls.Name.Texts;
            _SupplierTable.Address = controls.Address.Texts;
            _SupplierTable.phone = controls.phone.Texts;
            _SupplierTable.mobile = controls.mobile.Texts;
            _SupplierTable.email = controls.email.Texts;
            _SupplierTable.webSite = controls.webSite.Texts;

            _SupplierTable.GroupName = controls.GroupName.Text;
            _SupplierTable.AcountTree = controls.AcountTree.Text;
            _SupplierTable.IsAvtive = controls.IsAvtive.Checked;
            _SupplierTable.AllowEdit = controls.AllowEdit.Checked;
        }

        private void MapControlsFromItem(SuplierControls controls)
        {
            controls.Code.Texts = _SupplierTable.Code;
            controls.Name.Texts = _SupplierTable.Name;
            controls.Address.Texts = _SupplierTable.Address;
            controls.phone.Texts = _SupplierTable.phone;
            controls.mobile.Texts = _SupplierTable.mobile;
            controls.email.Texts = _SupplierTable.email;
            controls.webSite.Texts = _SupplierTable.webSite;

            controls.GroupName.Text = _SupplierTable.GroupName;
            controls.AcountTree.Text = _SupplierTable.AcountTree;
            controls.IsAvtive.Checked = Convert.ToBoolean(_SupplierTable.IsAvtive);
            controls.AllowEdit.Checked = Convert.ToBoolean(_SupplierTable.AllowEdit);
        }

        #endregion

        #region Save / New
        public void Save(SuplierControls controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                MapControlsToItem(controls);
                var parentAccount = GetOrCreateSuppliersParentAccount(db);

                if (_SupplierTable.ID == 0)
                {
                    var supplierAccount = CreateSupplierAccount(
                        db,
                        parentAccount,
                        _SupplierTable.Name
                    );

                    _SupplierTable.AccountID = supplierAccount.ID;
                    db.SupplierTables.InsertOnSubmit(_SupplierTable);
                }
                else
                {
                    db.SupplierTables.Attach(_SupplierTable);
                }

                db.SubmitChanges();
            }

            new OkSave().ShowDialog();
        }

        public void New(SuplierControls controls)
        {
            _SupplierTable = new DAL.SupplierTable
            {
                Code = GetMaxNumberSup()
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
                gridView.DataSource = db.SupplierTables.ToList();
            }
        }
        public void SlectedFromDataGridView(int id, SuplierControls controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                _SupplierTable = db.SupplierTables.First(s => s.ID == id);
                MapControlsFromItem(controls);
            }
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = db.SupplierTables
                    .Where(p => p.Name.Contains(keyword))
                    .Select(p => new
                    {
                        p.Name,
                        p.AcountTree,
                        p.Code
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
                db.SupplierTables.Attach(_SupplierTable);
                db.SupplierTables.DeleteOnSubmit(_SupplierTable);
                db.SubmitChanges();
            }

            new successfulDeleted().ShowDialog();
        }

        #endregion

        #region Numbers

        private string GetMaxNumberSup()
        {
            using (var db = new DAL.dbDataContext())
            {
                var maxcode = db.SupplierTables.Select(x => x.Code).Max();
                return GetNextNumberCode.GetNextNumber(maxcode, "1101001");
            }
        }

        private string GetMaxNumberParnet()
        {
            using (var db = new DAL.dbDataContext())
            {
                var maxcode = db.Accounts.Select(x => x.AccountCode).Max();
                return GetNextNumberCode.GetNextNumber(maxcode, "1101");
            }
        }

        #endregion

        #region ComboBox
        public void SelectedComboBox(comboBoxGroup units)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(
                    units.GroupName,
                    db.Pharma_Infos.Select(c => new { c.ID, c.PharmaName }).ToList(),
                    "PharmaName",
                    "ID"
                );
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

        private DAL.Account GetOrCreateSuppliersParentAccount(DAL.dbDataContext db)
        {
            var parent = db.Accounts.FirstOrDefault(a => a.Name == "الموردون");

            if (parent == null)
            {
                parent = new DAL.Account
                {
                    Name = "الموردون",
                    AccountCode = GetMaxNumberParnet(),
                    ParentID = null,
                    IsActive = true
                };

                db.Accounts.InsertOnSubmit(parent);
                db.SubmitChanges();
            }

            return parent;
        }

        private DAL.Account CreateSupplierAccount(
            DAL.dbDataContext db,
            DAL.Account parent,
            string supplierName)
        {
            var account = new DAL.Account
            {
                Name = supplierName,
                AccountCode = GetMaxNumberSup(),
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
