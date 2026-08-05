using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;
using static system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_voucher.Model.model;

namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_voucher.Model
{
    internal class Payment_voucher_DB
    {
        DAL.Payment_voucher _Payment_voucher;

        #region Controls
        private void GetDataForSave(PaymenControl controls)
        {
            _Payment_voucher.Code = controls.Code.Texts;
            _Payment_voucher.PaymentType = controls.PaymentType.Text ;
            _Payment_voucher.PaymentCurrency = controls.PaymentCurrency.Text ;
            _Payment_voucher.ExchangeRate =Convert.ToInt32( controls.ExchangeRate.Texts) ;
            _Payment_voucher.PaymentDate = controls.PaymentDate.Value ;
            _Payment_voucher.PaymentBox = controls.PaymentBox .Text;
            _Payment_voucher.PaymentBranch = controls.PaymentBranch.Text ;
            _Payment_voucher.SupplierNumber = Convert.ToInt32(controls.SupplierNumber.Texts );
            _Payment_voucher.SupplierName =  controls.SupplierName.Texts ;
            _Payment_voucher.PaymentAmount = Convert.ToInt32( controls.PaymentAmount.Texts );
            _Payment_voucher.PaymentStatement =  controls.PaymentStatement.Texts ;
            _Payment_voucher.PaymentNote =  controls.PaymentNote.Texts ;
        }
        private void SetDataForNew(PaymenControl controls)
        {
            controls.Code.Texts = _Payment_voucher.Code;
            controls.PaymentType.Text = _Payment_voucher.PaymentType;
            controls.PaymentCurrency.Text = _Payment_voucher.PaymentCurrency;
            controls.ExchangeRate.Texts = _Payment_voucher.ExchangeRate.ToString();
           // controls.PaymentDate.Value = _Payment_voucher.PaymentDate.Value;
            controls.PaymentBox.Text = _Payment_voucher.PaymentBox;
            controls.PaymentBranch.Text = _Payment_voucher.PaymentBranch;
            controls.SupplierNumber.Texts = _Payment_voucher.SupplierNumber.ToString();
            controls.SupplierName.Texts = _Payment_voucher.SupplierName;
            controls.PaymentAmount.Texts = _Payment_voucher.PaymentAmount.ToString();
            controls.PaymentStatement.Texts = _Payment_voucher.PaymentStatement;
            controls.PaymentNote.Texts = _Payment_voucher.PaymentNote;
        }
        #endregion

        #region Save / new
        public void Save(PaymenControl controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                GetDataForSave(controls);

                if (_Payment_voucher.ID == 0)
                {
                    db.Payment_vouchers.InsertOnSubmit(_Payment_voucher);
                    if (_Payment_voucher == null) return;
                }
                else
                {
                    var oldEntries = db.Journal_Entries.Where(x => x.ReferenceID == _Payment_voucher.ID && x.Description.Contains("سند صرف")).ToList();
                    foreach (var entry in oldEntries)
                    {
                        var details = db.Journal_Details.Where(d => d.EntryID == entry.ID);
                        db.Journal_Details.DeleteAllOnSubmit(details);
                    }
                    db.Journal_Entries.DeleteAllOnSubmit(oldEntries);
                    db.Payment_vouchers.Attach(_Payment_voucher);
                    db.Refresh(System.Data.Linq.RefreshMode.KeepCurrentValues, _Payment_voucher);
                }
                db.SubmitChanges();
                var cashBox = db.Drawers.FirstOrDefault(d => d.Name == controls.PaymentBox.Text);
                int cashAccID = cashBox?.AccountID ?? 0;
                var supplier = db.SupplierTables.FirstOrDefault(s => s.Name == controls.SupplierName.Texts);
                int supplierAccID = supplier?.AccountID ?? 0;
                if (cashAccID == 0 || supplierAccID == 0)
                {
                    MessageBox.Show("تأكد من اختيار صندوق ومورد مرتبطين بحسابات محاسبية.");
                }
                var entryHeader = new DAL.Journal_Entry
                {
                    EntryDate = _Payment_voucher.PaymentDate ?? DateTime.Now,
                    ReferenceID = _Payment_voucher.ID,
                    Description = $"سند صرف رقم {_Payment_voucher.Code} للمورد {_Payment_voucher.SupplierName}"
                };
                db.Journal_Entries.InsertOnSubmit(entryHeader);
                db.SubmitChanges();
                decimal amount = Convert.ToDecimal(_Payment_voucher.PaymentAmount);
                db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
                {
                    EntryID = entryHeader.ID,
                    AccountID = supplierAccID,
                    Debit = amount,
                    Credit = 0
                });
                db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
                {
                    EntryID = entryHeader.ID,
                    AccountID = cashAccID,
                    Debit = 0,
                    Credit = amount
                });
                db.SubmitChanges();
            }

            new OkSave().ShowDialog();
        }

        public void New(PaymenControl controls)
        {
            _Payment_voucher = new DAL.Payment_voucher { Code = GetMaxNumber() };
            SetDataForNew(controls);
        }
        #endregion

        #region ComboBox
        public void SelectedComboBox(PaymenControl controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(controls.PaymentCurrency, db.Currency_tabels.Select(c => new { c.ID, c.NameAr }).ToList(), "NameAr", "ID");
                BindCombo(controls.PaymentBox, db.Drawers.Select(c => new { c.ID, c.Name }).ToList(), "Name", "ID");
                BindCombo(controls.PaymentBranch, db.Pharma_Infos.Select(c => new { c.ID, c.PharmaName }).ToList(), "PharmaName", "ID");
            }
        }
        private void BindCombo(ComboBox combo, object dataSource, string displayMember, string valueMember)
        {
            combo.DataSource = dataSource;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }
        #endregion

        #region Grid / Search
        public void SelectedData(DataGridView gridView)
        {
            using (var db = new DAL.dbDataContext())
            {
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = db.Payment_vouchers.ToList();
            }
        }
        public void SlectedFromDataGridView(int id, PaymenControl controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                _Payment_voucher = db.Payment_vouchers.First(s => s.ID == id);
                SetDataForNew(controls);
            }
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = db.Payment_vouchers
                    .Where(p => p.SupplierName.Contains(keyword))
                    .Select(p => new
                    {
                        p.SupplierName,
                        p.PaymentAmount,
                        p.Code,
                        p.ExchangeRate,
                        p.ID,
                        p.PaymentType,
                        p.PaymentNote,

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
                db.Payment_vouchers.Attach(_Payment_voucher);
                db.Payment_vouchers.DeleteOnSubmit(_Payment_voucher);
                db.SubmitChanges();
            }

            new successfulDeleted().ShowDialog();
        }
        #endregion
        private string GetMaxNumber()
        {
            string maxcode;
            using (var db = new DAL.dbDataContext())
            {
                maxcode = db.Payment_vouchers.Select(x => x.Code).Max();
            }
            return GetNextNumberCode.GetNextNumber(maxcode, "100001");
        }
    }
}
