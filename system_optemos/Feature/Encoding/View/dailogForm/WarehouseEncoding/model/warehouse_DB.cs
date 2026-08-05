using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;

namespace system_optemos.Feature.Encoding.View.dailogForm.WarehouseEncoding.model
{
    internal class warehouse_DB
    {
        DAL.Warehouse_tabel _Warehouse;

        #region Save / New
        public void Save(
            RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            ComboBox Branch,
            CheckBox checkBox
            )
        {
            {
                using (var db = new DAL.dbDataContext())
                {
                    _Warehouse.Code = Code.Texts;
                    _Warehouse.nameAr = NameAR.Texts;
                    _Warehouse.nameEn = NameEN.Texts;
                    _Warehouse.Branch = Branch.Text;
                    _Warehouse.IsActive = checkBox.Checked;

                    var parentAccount = GetOrCreateWarehouseParentAccount(db);

                    if (_Warehouse.ID == 0)
                    {
                        var warehouseAccount = CreateWarehouseAccount(
                            db,
                            parentAccount,
                            _Warehouse.nameAr
                        );
                        _Warehouse.AccountID = warehouseAccount.ID;
                        db.Warehouse_tabels.InsertOnSubmit(_Warehouse);
                    }
                    else
                    {
                        db.Warehouse_tabels.Attach(_Warehouse);
                    }

                    db.SubmitChanges();
                }

                new OkSave().ShowDialog();
            }
        }
        public void New(
                RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            ComboBox Branch,
            CheckBox checkBox
            )
        {
            _Warehouse = new DAL.Warehouse_tabel { Code=GetMaxWarehouseCode()};

            Code.Texts = _Warehouse.Code;
            NameAR.Texts = _Warehouse.nameAr;
            NameEN.Texts = _Warehouse.nameEn;
            Branch.Text = _Warehouse.Branch;
            checkBox.Checked = Convert.ToBoolean(_Warehouse.IsActive);
        }
        #endregion

        #region selectedData
        public void SelectedData(DataGridView gridView, ComboBox GropType)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.Warehouse_tabels;

            var DataGroupType = db.Pharma_Infos
              .Select(c => new { c.ID, c.PharmaName })
              .ToList();

            GropType.DataSource = DataGroupType;
            GropType.DisplayMember = "PharmaName";
            GropType.ValueMember = "ID";
        }
        public void SlectedFromDataGridView(
            int id,
                RJTextBox Code,
            RJTextBox NameAR,
            RJTextBox NameEN,
            ComboBox Branch,
            CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            _Warehouse = db.Warehouse_tabels.Where(s => s.ID == id).First();

            Code.Texts = _Warehouse.Code;
            NameAR.Texts = _Warehouse.nameAr;
            NameEN.Texts = _Warehouse.nameEn;

            Branch.Text = _Warehouse.Branch;

            checkBox.Checked = Convert.ToBoolean(_Warehouse.IsActive);
        }
        #endregion

        #region search / DeleteData
        public void SearchData(DataGridView gridView, string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.Warehouse_tabels.Where(p =>
                                p.nameAr.Contains(keyword)
                         )
                         .Select(p => new
                         {
                             p.nameAr,
                             p.nameEn,
                             p.Code,
                             p.Branch,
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
                db.Warehouse_tabels.Attach(_Warehouse);
                db.Warehouse_tabels.DeleteOnSubmit(_Warehouse);
                db.SubmitChanges();
                successfulDeleted _successfulDeleted = new successfulDeleted();
                _successfulDeleted.ShowDialog();
            }
            else
            {

            }

        }
        #endregion

        #region Accounts

        private DAL.Account GetOrCreateWarehouseParentAccount(DAL.dbDataContext db)
        {
            var parent = db.Accounts.FirstOrDefault(a => a.Name == "المخازن");

            if (parent == null)
            {
                parent = new DAL.Account
                {
                    Name = "المخازن",
                    AccountCode = GetMaxWarehouseParentCode(db),
                    ParentID = null,
                    IsActive = true
                };

                db.Accounts.InsertOnSubmit(parent);
                db.SubmitChanges();
            }

            return parent;
        }

        private DAL.Account CreateWarehouseAccount(
            DAL.dbDataContext db,
            DAL.Account parent,
            string warehouseName
        )
        {
            var account = new DAL.Account
            {
                Name = warehouseName,
                AccountCode = GetMaxWarehouseCode(),
                ParentID = parent.ID,
                IsActive = true
            };

            db.Accounts.InsertOnSubmit(account);
            db.SubmitChanges();

            return account;
        }
        #endregion

        #region GetMaxNumber
        private string GetMaxWarehouseCode()
        {
            using (var db = new DAL.dbDataContext())
            {
                var maxcode = db.Warehouse_tabels.Select(x => x.Code).Max();
                return GetNextNumberCode.GetNextNumber(maxcode, "1301001");
            }
        }
        private string GetMaxWarehouseParentCode(DAL.dbDataContext db)
        {
            var maxcode = db.Accounts.Select(x => x.AccountCode).Max();
            return GetNextNumberCode.GetNextNumber(maxcode, "1301");
        }
        #endregion
    }
}
