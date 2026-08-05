using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;
using static system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.Model.model;

namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher.Model
{
    internal class Payment_reciptvoucher_DB
    {
        DAL.Payment_recipt_voucher _Payment_recipt_voucher;

        #region Controls
        private void GetDataForSave(PaymenRecCptontrol controls)
        {
            _Payment_recipt_voucher.Code = controls.Code.Texts;
            _Payment_recipt_voucher.PaymentType = controls.PaymentType.Text ;
            _Payment_recipt_voucher.PaymentCurrency = controls.PaymentCurrency.Text ;
            _Payment_recipt_voucher.ExchangeRate =Convert.ToInt32( controls.ExchangeRate.Texts) ;
            _Payment_recipt_voucher.PaymentDate = controls.PaymentDate.Value ;
            _Payment_recipt_voucher.PaymentBox = controls.PaymentBox .Text;
            _Payment_recipt_voucher.PaymentBranch = controls.PaymentBranch.Text ;
            _Payment_recipt_voucher.SupplierNumber = Convert.ToInt32(controls.SupplierNumber.Texts );
            _Payment_recipt_voucher.SupplierName =  controls.SupplierName.Texts ;
            _Payment_recipt_voucher.PaymentAmount = Convert.ToInt32( controls.PaymentAmount.Texts );
            _Payment_recipt_voucher.PaymentStatement =  controls.PaymentStatement.Texts ;
            _Payment_recipt_voucher.PaymentNote =  controls.PaymentNote.Texts ;
        }
        private void SetDataForNew(PaymenRecCptontrol controls)
        {
            controls.Code.Texts = _Payment_recipt_voucher.Code;
            controls.PaymentType.Text = _Payment_recipt_voucher.PaymentType;
            controls.PaymentCurrency.Text = _Payment_recipt_voucher.PaymentCurrency;
            controls.ExchangeRate.Texts = _Payment_recipt_voucher.ExchangeRate.ToString();
           // controls.PaymentDate.Value = _Payment_voucher.PaymentDate.Value;
            controls.PaymentBox.Text = _Payment_recipt_voucher.PaymentBox;
            controls.PaymentBranch.Text = _Payment_recipt_voucher.PaymentBranch;
            controls.SupplierNumber.Texts = _Payment_recipt_voucher.SupplierNumber.ToString();
            controls.SupplierName.Texts = _Payment_recipt_voucher.SupplierName;
            controls.PaymentAmount.Texts = _Payment_recipt_voucher.PaymentAmount.ToString();
            controls.PaymentStatement.Texts = _Payment_recipt_voucher.PaymentStatement;
            controls.PaymentNote.Texts = _Payment_recipt_voucher.PaymentNote;
        }
        #endregion

        #region Save / new
        public void Save(PaymenRecCptontrol controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                GetDataForSave(controls);

                if (_Payment_recipt_voucher.ID == 0)
                {
                    db.Payment_recipt_vouchers.InsertOnSubmit(_Payment_recipt_voucher);
                    if (_Payment_recipt_voucher == null) return;
                }
                else
                {
                    var oldEntries = db.Journal_Entries.Where(x => x.ReferenceID == _Payment_recipt_voucher.ID && x.Description.Contains("سند قبض")).ToList();
                    foreach (var entry in oldEntries)
                    {
                        var details = db.Journal_Details.Where(d => d.EntryID == entry.ID);
                        db.Journal_Details.DeleteAllOnSubmit(details);
                    }
                    db.Journal_Entries.DeleteAllOnSubmit(oldEntries);
                    db.Payment_recipt_vouchers.Attach(_Payment_recipt_voucher);
                    db.Refresh(System.Data.Linq.RefreshMode.KeepCurrentValues, _Payment_recipt_voucher);
                }
                db.SubmitChanges();


                var cashBox = db.Drawers.FirstOrDefault(d => d.Name == controls.PaymentBox.Text);
                int cashAccID = cashBox?.AccountID ?? 0;

                var customer = db.CustomerTables.FirstOrDefault(s => s.Name == controls.SupplierName.Texts);
                int customerAccID = customer?.AccountID ?? 0;

                if (cashAccID == 0 || customerAccID == 0)
                {
                    MessageBox.Show("تأكد من اختيار صندوق وعميل مرتبطين بحسابات محاسبية.");
                    return;
                }

             
                var entryHeader = new DAL.Journal_Entry
                {
                    EntryDate = _Payment_recipt_voucher.PaymentDate ?? DateTime.Now,
                    ReferenceID = _Payment_recipt_voucher.ID,
                    Description = $"سند قبض رقم {_Payment_recipt_voucher.Code} من العميل {_Payment_recipt_voucher.SupplierName}"
                };
                db.Journal_Entries.InsertOnSubmit(entryHeader);
                db.SubmitChanges();

                decimal amount = Convert.ToDecimal(_Payment_recipt_voucher.PaymentAmount);

              
                db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
                {
                    EntryID = entryHeader.ID,
                    AccountID = cashAccID,
                    Debit = amount,
                    Credit = 0
                });

                db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
                {
                    EntryID = entryHeader.ID,
                    AccountID = customerAccID,
                    Debit = 0,
                    Credit = amount
                });

                db.SubmitChanges();
            }

            new OkSave().ShowDialog();
        }

        public void New(PaymenRecCptontrol controls)
        {
            _Payment_recipt_voucher = new DAL.Payment_recipt_voucher { Code = GetMaxNumber() };
            SetDataForNew(controls);
        }
        #endregion

        #region ComboBox
        public void SelectedComboBox(PaymenRecCptontrol controls)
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
                gridView.DataSource = db.Payment_recipt_vouchers.ToList();
            }
        }
        public void SlectedFromDataGridView(int id, PaymenRecCptontrol controls)
        {
            using (var db = new DAL.dbDataContext())
            {
                _Payment_recipt_voucher = db.Payment_recipt_vouchers.First(s => s.ID == id);
                SetDataForNew(controls);
            }
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = db.Payment_recipt_vouchers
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
                db.Payment_recipt_vouchers.Attach(_Payment_recipt_voucher);
                db.Payment_recipt_vouchers.DeleteOnSubmit(_Payment_recipt_voucher);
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
                maxcode = db.Payment_recipt_vouchers.Select(x => x.Code).Max();
            }
            return GetNextNumberCode.GetNextNumber(maxcode, "100001");
        }
    }
}
