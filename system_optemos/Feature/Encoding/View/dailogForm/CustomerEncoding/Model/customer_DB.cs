using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;
using static system_optemos.Feature.Encoding.View.dailogForm.CustomerEncoding.Model.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.CustomerEncoding.Model
{
    internal class customer_DB
    {
        DAL.CustomerTable _CustomerTable;

        #region Controls
        private void GetDataFromControls(CustomerEncodingControl controls)
        {
            _CustomerTable.Code = controls.Code.Texts;
            _CustomerTable.Name = controls.customerName.Texts;
            _CustomerTable.Debt_ceiling =Convert.ToInt32( controls.Debt_ceiling.Texts);
            _CustomerTable.Mobile = controls.Mobile.Texts;
            _CustomerTable.phone = controls.phone.Texts;
            _CustomerTable.email = controls.email.Texts;
            _CustomerTable .address= controls.address.Texts;
            _CustomerTable .street= controls.street.Text;
            _CustomerTable.Area = controls.Area.Text;
            _CustomerTable.IsAvtive = controls.IsAvtive.Checked;
        }
       private void SetDataToControls(CustomerEncodingControl controls)
        {
            controls.Code.Texts = _CustomerTable.Code;
            controls.customerName.Texts = _CustomerTable.Name;

            controls.Debt_ceiling.Texts = _CustomerTable.Debt_ceiling.ToString();

            controls.Mobile.Texts = _CustomerTable.Mobile;
            controls.phone.Texts = _CustomerTable.phone;
            controls.email.Texts = _CustomerTable.email;
            controls.address.Texts = _CustomerTable.address;

            controls.street.Text = _CustomerTable.street;
            controls.Area.Text = _CustomerTable.Area;

            controls.IsAvtive.Checked = Convert.ToBoolean(_CustomerTable.IsAvtive); 
        }
        #endregion

        #region Save / New
        public void Save(CustomerEncodingControl controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                GetDataFromControls(controls);
                var parentAccount = GetOrCreateSuppliersParentAccount(db);

                if (_CustomerTable.ID == 0)
                {
                    var CustomerAcount = CreateSupplierAccount(
                        db,
                        parentAccount,
                        _CustomerTable.Name
                    );

                    _CustomerTable.AccountID = CustomerAcount.ID;
                    db.CustomerTables.InsertOnSubmit(_CustomerTable);
                }
                else
                {
                    db.CustomerTables.Attach(_CustomerTable);
                }

                db.SubmitChanges();
            }

            new OkSave().ShowDialog();
        }

        public void New(CustomerEncodingControl controls)
        {
            _CustomerTable = new DAL.CustomerTable
            {
                Code = GetMaxNumberSup()
            };
            SetDataToControls(controls);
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
               
                db.CustomerTables.Attach(_CustomerTable);
                db.CustomerTables.DeleteOnSubmit(_CustomerTable);
                db.SubmitChanges();
            }
            new successfulDeleted().ShowDialog();
        }
        #endregion

        #region Accounts

        private DAL.Account GetOrCreateSuppliersParentAccount(DAL.dbDataContext db)
        {
            var parent = db.Accounts.FirstOrDefault(a => a.Name == "العملاء");

            if (parent == null)
            {
                parent = new DAL.Account
                {
                    Name = "العملاء",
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
            string CustomerName)
        {
            var account = new DAL.Account
            {
                Name = CustomerName,
                AccountCode = GetMaxNumberSup(),
                ParentID = parent.ID,
                IsActive = true
            };

            db.Accounts.InsertOnSubmit(account);
            db.SubmitChanges();

            return account;
        }

        #endregion

        #region Numbers

        private string GetMaxNumberSup()
        {
            using (var db = new DAL.dbDataContext())
            {
                var maxcode = db.CustomerTables.Select(x => x.Code).Max();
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

        #region Grid / Search

        public void SelectedData(DataGridView gridView)
        {
            using (var db = new DAL.dbDataContext())
            {
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = db.CustomerTables.ToList();
            }
        }
        public void SlectedFromDataGridView(int id, CustomerEncodingControl controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                _CustomerTable = db.CustomerTables.First(s => s.ID == id);
                SetDataToControls(controls);
            }
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = db.CustomerTables
                    .Where(p => p.Name.Contains(keyword))
                    .Select(p => new
                    {
                        p.Name,
                        p.Code
                    })
                    .ToList();

                gridView.AutoGenerateColumns = false;
                gridView.DataSource = data;
            }
        }

        #endregion
    }
}
