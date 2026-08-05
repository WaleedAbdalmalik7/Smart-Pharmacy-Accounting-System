using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Transactions;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Modle.model;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.ruturn_model;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.purchase_returns.Model
{
    internal class purchase_returns_DB
    {
        DAL.purchas_invoice _purchas_invoice;
        DAL.PurchaseReturnInvoice _PurchaseReturnInvoice;
        int Quntity;
        int Bouns;
        #region GetHead

        private void getControlHeaderInvoice(ruturn_incoiveHeader controls)
        {
            _PurchaseReturnInvoice.InternalSequence = controls.InternalSequence.Texts;
            _PurchaseReturnInvoice.invoiceType = controls.invoiceType.Text;
            _PurchaseReturnInvoice.ExchangeRate = Convert.ToSingle(controls.ExchangeRate.Texts);
            _PurchaseReturnInvoice.Note = controls.Note.Texts;
            _PurchaseReturnInvoice.PurchaseCurrency = controls.Currency.Text;
           // _PurchaseReturnInvoice.referenceNumber = Convert.ToInt32(controls.referenceNumber.Texts);
            _PurchaseReturnInvoice.ReturnDate = controls.invceDate.Value;
            _PurchaseReturnInvoice.WharehouseGroup = controls.WharehouseGroup.Text;
            _PurchaseReturnInvoice.wharehouse = controls.wharehouse.Text;
            _PurchaseReturnInvoice.supplier = controls.Supplier.Text;
            _PurchaseReturnInvoice.CreditAccount = controls.CreditAcount.Text;
            _PurchaseReturnInvoice.TotalValue = Convert.ToInt32(controls.TotalValue.Texts);
            _PurchaseReturnInvoice.TotalAfterDiscount = Convert.ToInt32(controls.TotalAfterDiscount.Texts);

        }
        private void SetControlHeaderInvoice(ruturn_incoiveHeader controls)
        {
            controls.InternalSequence.Texts = _PurchaseReturnInvoice.InternalSequence;
            controls.invoiceType.Text = _PurchaseReturnInvoice.invoiceType;
            controls.ExchangeRate.Texts = _PurchaseReturnInvoice.ExchangeRate.ToString();
            controls.Note.Texts = _PurchaseReturnInvoice.Note;
            controls.Currency.Text = _PurchaseReturnInvoice.PurchaseCurrency;
            //controls.referenceNumber.Texts = _PurchaseReturnInvoice.referenceNumber.ToString();
            controls.WharehouseGroup.Text = _PurchaseReturnInvoice.WharehouseGroup;
            controls.wharehouse.Text = _PurchaseReturnInvoice.wharehouse;
            controls.Currency.Text = _PurchaseReturnInvoice.PurchaseCurrency;
            controls.Supplier.Text = _PurchaseReturnInvoice.supplier;
            controls.CreditAcount.Text = _PurchaseReturnInvoice.CreditAccount;
            controls.TotalValue.Texts = _PurchaseReturnInvoice.TotalValue.ToString();
            controls.TotalAfterDiscount.Texts = _PurchaseReturnInvoice.TotalAfterDiscount.ToString();

        }

        #endregion
        public void GetItemBatches(DataGridView gridView, int itemId)
        {
            using (var db = new DAL.dbDataContext())
            {
                var batches = from s in db.PH_Stocks
                              join i in db.Items on s.ItemID equals i.ID
                              where s.ItemID == itemId && s.Quantity > 0
                              select new
                              {
                                  BatchID = s.ID,
                                  ItemName = i.Name,
                                  ItemCode = i.Code,
                                  AvailableQty = s.Quantity,
                                  ExpiryDate = s.ExpiryDate,
                                  PurchaseInvoiceID = s.PurchaseInvoiceID
                              };

                gridView.DataSource = batches.ToList();
            }
        }

        public void Save(ruturn_incoiveHeader controls, DataGridView dgv)
        {
            using (var scope = new TransactionScope())
            {
                using (var db = new DAL.dbDataContext())
                {
                    try
                    {
                        var supplier = db.SupplierTables.FirstOrDefault(s => s.Name == controls.Supplier.Text);
                        int? supplierAccID = supplier?.AccountID;

                        var cashBox = db.Drawers.FirstOrDefault(d => d.Name == controls.CreditAcount.Text);
                        int? cashAccID = cashBox?.AccountID;

                        var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.wharehouse.Text);
                        int? inventoryAccID = warehouse?.AccountID;

                        bool isCash = controls.invoiceType.Text == "نقدي" || controls.invoiceType.Text == "اجل";

                        if (_PurchaseReturnInvoice.ID == 0)
                        {
                            db.PurchaseReturnInvoices.InsertOnSubmit(_PurchaseReturnInvoice);
                        }
                        else
                        {
                            var oldDetails = db.PurchaseReturnInvoiceDetails.Where(x => x.ReturnInvoiceID == _PurchaseReturnInvoice.ID).ToList();
                            foreach (var oldItem in oldDetails)
                            {
                                var batch = db.PH_Stocks.FirstOrDefault(s =>
                                    s.ItemID == oldItem.ItemID &&
                                    s.ExpiryDate == oldItem.ExpiryDate); 

                                if (batch != null)
                                {
                                    batch.Quantity += oldItem.Quantity; 
                                }
                            }
                            db.PurchaseReturnInvoiceDetails.DeleteAllOnSubmit(oldDetails);

                            var oldEntries = db.Journal_Entries.Where(x => x.ReferenceID == _PurchaseReturnInvoice.ID && x.Description.Contains("مرتجع")).ToList();
                            foreach (var entry in oldEntries)
                            {
                                var details = db.Journal_Details.Where(d => d.EntryID == entry.ID);
                                db.Journal_Details.DeleteAllOnSubmit(details);
                            }
                            db.Journal_Entries.DeleteAllOnSubmit(oldEntries);

                            _PurchaseReturnInvoice = db.PurchaseReturnInvoices.Single(x => x.ID == _PurchaseReturnInvoice.ID);
                        }
                        getControlHeaderInvoice(controls);
                        db.SubmitChanges();

                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string itemCode = row.Cells["ItmNumber"].Value?.ToString();
                            int returnQty = Convert.ToInt32(row.Cells["Quantity"].Value);
                            int originalPurchaseInvoiceID = Convert.ToInt32(row.Cells["PurchaseInvoiceID"].Value);
                            string expiryDate = row.Cells["ExpiryDate"].Value?.ToString();
                            string invoiceType = row.Cells["invoiceType"].Value?.ToString();
                            int referenceNumber = Convert.ToInt32(row.Cells["referenceNumber"].Value);
                            int _Bonus = Convert.ToInt32(row.Cells["Bonus"].Value);
                            int priceAfterBonus = Convert.ToInt32(row.Cells["priceAfterBonus"].Value);
                            var item = db.Items.FirstOrDefault(i => i.Code == itemCode);
                            if (item == null) continue;

                            var batch = db.PH_Stocks.FirstOrDefault(s =>
                                s.ItemID == item.ID &&
                                s.PurchaseInvoiceID == originalPurchaseInvoiceID &&
                                s.ExpiryDate == expiryDate);

                            if (batch != null)
                            {
                                if (batch.Quantity >= returnQty)
                                {
                                    batch.Quantity -= returnQty; 

                                    var detail = new DAL.PurchaseReturnInvoiceDetail
                                    {
                                        ReturnInvoiceID = _PurchaseReturnInvoice.ID,
                                        ItemID = item.ID,
                                        Quantity = returnQty,
                                        UnitPrice = Convert.ToInt32(row.Cells["price"].Value),
                                        ExpiryDate = expiryDate,
                                        referenceNumber = referenceNumber,
                                        Bouns = _Bonus,
                                        TypePurhasInvoice = invoiceType,
                                        PriceAfterBouns = priceAfterBonus,
                                    };
                                    db.PurchaseReturnInvoiceDetails.InsertOnSubmit(detail);
                                }
                                else
                                {
                                    throw new Exception($"الكمية المرتجعة للصنف {item.Name} أكبر من المتاح حالياً.");
                                }
                            }
                        }
                        decimal totalAmount = Convert.ToDecimal(controls.TotalAfterDiscount.Texts);
                        var journalEntry = new DAL.Journal_Entry
                        {
                            EntryDate = DateTime.Now,
                            ReferenceID = _PurchaseReturnInvoice.ID,
                            Description = $"مرتجع مشتريات فاتورة رقم {_PurchaseReturnInvoice.ID}"
                        };
                        db.Journal_Entries.InsertOnSubmit(journalEntry);
                        db.SubmitChanges();

                        db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
                        {
                            EntryID = journalEntry.ID,
                            AccountID = isCash ? (cashAccID ?? 0) : (supplierAccID ?? 0),
                            Debit = totalAmount,
                            Credit = 0
                        });

                        db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
                        {
                            EntryID = journalEntry.ID,
                            AccountID = inventoryAccID ?? 0,
                            Debit = 0,
                            Credit = totalAmount
                        });

                        db.SubmitChanges();
                        scope.Complete();

                        dgv.Rows.Clear();
                        new OkSave().ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("خطأ أثناء الحفظ/التعديل: " + ex.Message);
                    }
                }
            }
        }
        public void New(ruturn_incoiveHeader controls)
        {
            _PurchaseReturnInvoice = new DAL.PurchaseReturnInvoice { InternalSequence = GetNextReturnNumber() };
            SetControlHeaderInvoice(controls);
        }
        #region GetData
        public void GetData(int id, ruturn_incoiveHeader controls, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                _PurchaseReturnInvoice = db.PurchaseReturnInvoices.SingleOrDefault(x => x.ID == id);
            
                if (_PurchaseReturnInvoice != null)
                {
                    SetControlHeaderInvoice(controls);
                    var details = (from d in db.PurchaseReturnInvoiceDetails
                                   join i in db.Items on d.ItemID equals i.ID
                                   join u in db.ItemUnits on i.ID equals u.itemID
                                   where d.ReturnInvoiceID == id
                                   select new
                                   {
                                       ItemCode = i.Code,
                                       Item_id = i.ID,
                                       ItemName = i.Name,
                                       UnitName = u.UnitName,
                                       d.Quantity,
                                       d.unit,
                                       d.Bouns,
                                       d.UnitPrice,
                                       d.ExpiryDate,
                                       d.PriceAfterBouns,
                                       d.TypePurhasInvoice,
                                       d.referenceNumber,
                                

                                       HighPrice = u.HighestSellingPrice,
                                       ItemColumn = i.Item_Column,
                                       ItemRow = i.Item_Row
                                   }).ToList();

                    dgv.Rows.Clear();
                    foreach (var item in details)
                    {
                        int rowIndex = dgv.Rows.Add();
                        DataGridViewRow row = dgv.Rows[rowIndex];

                        row.Cells["ItmNumber"].Value = item.ItemCode;

                        if (dgv.Columns.Contains("ItemName")) row.Cells["ItemName"].Value = item.ItemName;
                        if (dgv.Columns.Contains("unit")) row.Cells["unit"].Value = item.UnitName;

                        row.Cells["Quantity"].Value = item.Quantity;
                        row.Cells["Bonus"].Value = item.Bouns;
                        row.Cells["price"].Value = item.UnitPrice;
                        row.Cells["ExpiryDate"].Value = item.ExpiryDate;
                        row.Cells["priceAfterBonus"].Value = item.PriceAfterBouns;
                     //   row.Cells["item_id"].Value = item.Item_id;

                        if (dgv.Columns.Contains("referenceNumber")) row.Cells["referenceNumber"].Value = item.referenceNumber;
                        if (dgv.Columns.Contains("priceAfterBonus")) row.Cells["priceAfterBonus"].Value = item.PriceAfterBouns;
                        if (dgv.Columns.Contains("invoiceType")) row.Cells["invoiceType"].Value = item.TypePurhasInvoice;
                        if (dgv.Columns.Contains("Column")) row.Cells["column"].Value = item.ItemColumn;
                        if (dgv.Columns.Contains("row")) row.Cells["Row"].Value = item.ItemRow;
                    }
                }
            }
        }
        #endregion
        public void CreateReturnJournalEntry(DAL.dbDataContext db, int returnInvoiceID, decimal totalAmount, bool isCash, int? supplierAccID, int? cashAccID, int? inventoryAccID)
        {
            var entry = new DAL.Journal_Entry
            {
                EntryDate = DateTime.Now,
                ReferenceID = returnInvoiceID,
                Description = $"مرتجع مشتريات فاتورة رقم {returnInvoiceID}"
            };
            db.Journal_Entries.InsertOnSubmit(entry);
            db.SubmitChanges();

            // الطرف المدين (+): حساب الصندوق أو المورد (لأن أموالنا عادت أو نقص دينه)
            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
            {
                EntryID = entry.ID,
                AccountID = isCash ? (cashAccID ?? 0) : (supplierAccID ?? 0),
                Debit = totalAmount,
                Credit = 0
            });
            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
            {
                EntryID = entry.ID,
                AccountID = inventoryAccID ?? 0,
                Debit = 0,
                Credit = totalAmount
            });

            db.SubmitChanges();
        }

        public string GetNextReturnNumber()
        {
          string maxcode;
          using (var db = new DAL.dbDataContext())
          {
             maxcode = db.PurchaseReturnInvoices.Select(x => x.InternalSequence).Max();
          }
          return GetNextNumberCode.GetNextNumber(maxcode, "1");
        }

        #region GetData
        public void GetData(int id,int itemID, ruturn_incoiveHeader controls, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                _purchas_invoice = db.purchas_invoices
                                     .SingleOrDefault(x => x.ID == id);

                if (_purchas_invoice == null) return;

                var item = (from d in db.purchase_invioce_details
                            join i in db.Items on d.itemID equals i.ID
                            where d.Purchase_invoice_ID == id
                                 && d.itemID == itemID
                            select new
                            {
                                ItemCode = i.Code,
                                Item_id = i.ID,
                                ItemName = i.Name,
                                UnitName = d.unit,
                                d.Quantity,
                                d.Bouns,
                                d.QuantityNotArrive,
                                d.UnitPrice,
                                d.ExpiryDate,
                                d.PriceAfterBouns,
                                ItemColumn = i.Item_Column,
                                ItemRow = i.Item_Row
                            }).SingleOrDefault();

                if (item == null) return;

                int rowIndex = dgv.Rows.Add();
                var row = dgv.Rows[rowIndex];

                row.Cells["ItmNumber"].Value = item.ItemCode;
                row.Cells["ItemName"].Value = item.ItemName;
                row.Cells["unit"].Value = item.UnitName;
                //row.Cells["Quantity"].Value = item.Quantity;
                Quntity =Convert.ToInt32( item.Quantity);
                Bouns =Convert.ToInt32( item.Bouns);
                row.Cells["Quantity"].Value = "0";
                //row.Cells["Bonus"].Value = item.Bouns;
                row.Cells["Bonus"].Value = "0";
                row.Cells["price"].Value = item.UnitPrice;
                row.Cells["ExpiryDate"].Value = item.ExpiryDate;
                //row.Cells["priceAfterBonus"].Value = item.PriceAfterBouns;
                row.Cells["priceAfterBonus"].Value = "0";
                row.Cells["referenceNumber"].Value = _purchas_invoice.referenceNumber;
                row.Cells["invoiceType"].Value = _purchas_invoice.invoiceType;
                row.Cells["PurchaseInvoiceID"].Value = _purchas_invoice.ID;
            }
        }
        public void CalculateReturnWithBonus(DataGridViewRow row,string title,string qountity,string curnt)
        {
            double baseQuantity = Quntity;
            double bonusAmount = Bouns;
            string Message;

            if (row.Cells["Quantity"].Value == null || string.IsNullOrEmpty(row.Cells["Quantity"].Value.ToString()))
                return;

            if (row.Cells["price"].Tag == null)
            {
                row.Cells["price"].Tag = row.Cells["price"].Value;
            }
            double originalPrice = Convert.ToDouble(row.Cells["price"].Tag);
            double enteredQuantity = Convert.ToDouble(row.Cells["Quantity"].Value);
            Message = $"{qountity}: ( {enteredQuantity} ) \n" +
                $"{curnt}: ( {baseQuantity} )";
            if(enteredQuantity > baseQuantity)
            {
                 new  falseMessage(Message, title).ShowDialog();
                 enteredQuantity = 0;
            }
            double totalRatio = bonusAmount / (baseQuantity + bonusAmount);

            double totalBonusResult = enteredQuantity * totalRatio;
            int actualBonus = (int)Math.Floor(totalBonusResult);
            double newQuantity = enteredQuantity - actualBonus;
            double fraction = Math.Round(totalBonusResult - actualBonus, 10);
            row.Cells["Bonus"].Value = actualBonus;
            row.Cells["Quantity"].Value = newQuantity;
            if (fraction > 0 && newQuantity > 0)
            {
                double priceAdjustment = (fraction * originalPrice) / newQuantity;
                row.Cells["price"].Value = Math.Round(originalPrice - priceAdjustment, 2);
            }
            else
            {
                row.Cells["price"].Value = originalPrice;
            }
        }

        #endregion

        #region ComboBox
        public void SelectedComboBox(ruturn_incoiveHeader units)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(units.WharehouseGroup, db.Pharma_Infos.Select(c => new { c.ID, c.PharmaName }).ToList(), "PharmaName", "ID");
                BindCombo(units.wharehouse, db.Warehouse_tabels.Select(c => new { c.ID, c.nameAr }).ToList(), "nameAr", "ID");
                BindCombo(units.Currency, db.Currency_tabels.Select(c => new { c.ID, c.NameAr }).ToList(), "NameAr", "ID");

                BindCombo(units.Supplier, db.SupplierTables.Select(c => new { c.ID, c.Name }).ToList(), "Name", "ID");

                var list1 = db.SupplierTables
              .Select(c => new { c.ID, c.Name });
                var list2 = db.Drawers
              .Select(a => new { ID = a.ID, a.Name });
                var combinedList = list1.Concat(list2).ToList();
                BindCombo(units.CreditAcount, combinedList, "Name", "ID");
            }
        }

        private void BindCombo(ComboBox combo, object dataSource, string displayMember, string valueMember)
        {
            combo.DataSource = dataSource;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }
        #endregion
    }

}
