using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Transactions;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Modle.model;
using system_optemos.Core.Service.MakeTextBoxNumber;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.Modle
{
    internal class invoice_purchase_DB
    {
        DAL.purchas_invoice _purchas_invoice;
        DAL.purchase_invioce_detail _purchase_invioce_detail;

        #region MapingControl
        private void getControlHeaderInvoice(incoiveHeader controls)
        {
            _purchas_invoice.InternalSequence = controls.InternalSequence.Texts;
            _purchas_invoice.invoiceType = controls.invoiceType.Text;
            _purchas_invoice.ExchangeRate = Convert.ToSingle(controls.ExchangeRate.Texts);
            _purchas_invoice.Note = controls.Note.Texts;
            _purchas_invoice.PurchaseCurrency = controls.Currency.Text;
            _purchas_invoice.referenceNumber = Convert.ToInt32(controls.referenceNumber.Texts);
            _purchas_invoice.InvoiceDate = controls.invceDate.Value;
            _purchas_invoice.WharehouseGroup = controls.WharehouseGroup.Text;
            _purchas_invoice.wharehouse = controls.wharehouse.Text;
            _purchas_invoice.supplier = controls.Supplier.Text;
            _purchas_invoice.CreditAccount = controls.CreditAcount.Text;
            _purchas_invoice.TotalValue = Convert.ToInt32(controls.TotalValue.Texts);
            _purchas_invoice.TotalAfterDiscount = Convert.ToInt32(controls.TotalAfterDiscount.Texts);

        }
        private void SetControlHeaderInvoice(incoiveHeader controls)
        {
            controls.InternalSequence.Texts = _purchas_invoice.InternalSequence;
            controls.invoiceType.Text = _purchas_invoice.invoiceType;
            controls.ExchangeRate.Texts = _purchas_invoice.ExchangeRate.ToString();
            controls.Note.Texts = _purchas_invoice.Note;
            controls.Currency.Text = _purchas_invoice.PurchaseCurrency;
            controls.referenceNumber.Texts = _purchas_invoice.referenceNumber.ToString();
            controls.WharehouseGroup.Text = _purchas_invoice.WharehouseGroup;
            controls.wharehouse.Text = _purchas_invoice.wharehouse;
            controls.Currency.Text = _purchas_invoice.PurchaseCurrency;
            controls.Supplier.Text = _purchas_invoice.supplier;
            controls.CreditAcount.Text = _purchas_invoice.CreditAccount;
            controls.TotalValue.Texts = _purchas_invoice.TotalValue.ToString();
            controls.TotalAfterDiscount.Texts = _purchas_invoice.TotalAfterDiscount.ToString();

        }
        private void SetDataForStock(DataGridView grid, DAL.dbDataContext db, incoiveHeader controls)
        {
            var wharehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.wharehouse.Text);
            int? wharehouse_ID = wharehouse?.ID;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                string itemCode = row.Cells["ItmNumber"].Value?.ToString();
                var item = db.Items.SingleOrDefault(x => x.Code == itemCode);
                if (item != null)
                {
                    var batch = new DAL.PH_Stock
                    {
                        ItemID = item.ID,
                        PurchaseInvoiceID = _purchas_invoice.ID,
                        Quantity = Convert.ToInt32(row.Cells["Quantity"].Value),
                        ExpiryDate = row.Cells["ExpiryDate"].Value.ToString(),
                        EntryDate = DateTime.Now,
                        WarehouseID = wharehouse_ID
                    };
                    db.PH_Stocks.InsertOnSubmit(batch);
                }
            }
        }
        private void GetControlDetailInvoice(DataGridView dgv, DAL.dbDataContext db)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                var detail = new DAL.purchase_invioce_detail();
                detail.unit = row.Cells["unit"].Value?.ToString();
                string item_ID = row.Cells["ItmNumber"].Value?.ToString();
                var item = db.Items.SingleOrDefault(x => x.Code == item_ID);

                if (item != null)
                {
                    detail.itemID = item.ID;

                    var itemUnit = db.ItemUnits.FirstOrDefault(u => u.itemID == item.ID);

                    if (itemUnit != null)
                    {
                        int newPrice;
                        if (int.TryParse(row.Cells["price"].Value?.ToString(), out newPrice))
                        {
                            itemUnit.itemPrcie = newPrice;
                        }
                    }
                }
                int intVal;
                DateTime dateVal;

                int.TryParse(row.Cells["Quantity"].Value?.ToString(), out intVal);
                detail.Quantity = intVal;

                int.TryParse(row.Cells["Bonus"].Value?.ToString(), out intVal);
                detail.Bouns = intVal;

                int.TryParse(row.Cells["QuantityNotArrived"].Value?.ToString(), out intVal);
                detail.QuantityNotArrive = intVal;

                int.TryParse(row.Cells["price"].Value?.ToString(), out intVal);
                detail.UnitPrice = intVal;

                detail.ExpiryDate = row.Cells["ExpiryDate"].Value?.ToString() ?? "";

                int.TryParse(row.Cells["priceAfterBonus"].Value?.ToString(), out intVal);
                detail.PriceAfterBouns = intVal;

                detail.Purchase_invoice_ID = _purchas_invoice.ID;

                db.purchase_invioce_details.InsertOnSubmit(detail);
            }
        }
        #endregion

        #region Save / New
        public void Save(
            incoiveHeader controls,
            DataGridView dgv,
            string txt_item,
            string txt_Stock,
            string txt_totalRequestedInInvoice,
            string txt_MaximumOrderLimit,
            string txt_head
            )
        {
            using (var db = new DAL.dbDataContext())
            {

                if (!ValidateMaxOrderQuantity
                    (dgv, db, out string error,txt_item,txt_Stock,txt_totalRequestedInInvoice,txt_MaximumOrderLimit))
                {
                    new falseMessage(error, txt_head).ShowDialog();
                    return;
                }
                var supplier = db.SupplierTables.FirstOrDefault(s => s.Name == controls.Supplier.Text);
                int? supplierAccID = supplier?.AccountID;

                var cashBox = db.Drawers.FirstOrDefault(d => d.Name == controls.CreditAcount.Text);
                int? cashAccID = cashBox?.AccountID;

                var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.wharehouse.Text);
                int? inventoryAccID = warehouse?.AccountID;


                bool isCash = controls.invoiceType.Text == "مشتروات نقدية";

                if (_purchas_invoice.ID == 0)
                {
                    if (_purchas_invoice == null) return;
                    db.purchas_invoices.InsertOnSubmit(_purchas_invoice);
                }
                else
                {
                    _purchas_invoice = db.purchas_invoices.Single(x => x.ID == _purchas_invoice.ID);
                }

                getControlHeaderInvoice(controls);
                db.SubmitChanges();

                GetControlDetailInvoice(dgv, db);
                db.SubmitChanges();

                SetDataForStock(dgv, db, controls);
                db.SubmitChanges();

                decimal totalAmount = Convert.ToDecimal(controls.TotalAfterDiscount.Texts);
                CreateJournalEntry(db, _purchas_invoice.ID, totalAmount, isCash, supplierAccID, cashAccID, inventoryAccID);

                dgv.Rows.Clear();
                new OkSave().ShowDialog();
            }
        }
        public void New(incoiveHeader controls)
        {
            _purchas_invoice = new DAL.purchas_invoice { InternalSequence = GetMaxNumber() };
            _purchase_invioce_detail = new DAL.purchase_invioce_detail();
            SetControlHeaderInvoice(controls);
        }
        #endregion

        #region ComboBox
        public void SelectedComboBox(invoiceCombo units)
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

        #region MaxNumberCode
        private string GetMaxNumber()
        {
            string maxcode;
            using (var db = new DAL.dbDataContext())
            {
                maxcode = db.purchas_invoices.Select(x => x.InternalSequence).Max();
            }
            return GetNextNumberCode.GetNextNumber(maxcode, "1");
        }
        #endregion

        #region GetData
        public void GetData(int id, incoiveHeader controls, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                _purchas_invoice = db.purchas_invoices.SingleOrDefault(x => x.ID == id);

                if (_purchas_invoice != null)
                {
                    SetControlHeaderInvoice(controls);
                    var details = (from d in db.purchase_invioce_details
                                   join i in db.Items on d.itemID equals i.ID
                                   join u in db.ItemUnits on i.ID equals u.itemID
                                   where d.Purchase_invoice_ID == id
                                   select new
                                   {
                                       ItemCode = i.Code,
                                       Item_id = i.ID,
                                       ItemName = i.Name,
                                       UnitName = u.UnitName,
                                       d.Quantity,
                                       d.unit,
                                       d.Bouns,
                                       d.QuantityNotArrive,
                                       d.UnitPrice,
                                       d.ExpiryDate,
                                       d.PriceAfterBouns,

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
                        row.Cells["QuantityNotArrived"].Value = item.QuantityNotArrive;
                        row.Cells["price"].Value = item.UnitPrice;
                        row.Cells["ExpiryDate"].Value = item.ExpiryDate;
                        row.Cells["priceAfterBonus"].Value = item.PriceAfterBouns;
                        row.Cells["item_id"].Value = item.Item_id;

                        if (dgv.Columns.Contains("highSalePrice")) row.Cells["highSalePrice"].Value = item.HighPrice;
                        if (dgv.Columns.Contains("Column")) row.Cells["column"].Value = item.ItemColumn;
                        if (dgv.Columns.Contains("row")) row.Cells["Row"].Value = item.ItemRow;
                    }
                }
            }
        }
        #endregion

        #region MaxOrderQuantity
        private bool ValidateMaxOrderQuantity(
            DataGridView dgv,
            DAL.dbDataContext db,
            out string errorMessage,
            string txt_item,
            string txt_Stock,
            string txt_totalRequestedInInvoice,
            string txt_MaximumOrderLimit
            )
        {
            errorMessage = "";

            var gridTotals = new Dictionary<string, int>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                string itemCode = row.Cells["ItmNumber"].Value?.ToString();
                if (string.IsNullOrEmpty(itemCode)) continue;

                int qty = 0;
                int.TryParse(row.Cells["Quantity"].Value?.ToString(), out qty);

                if (gridTotals.ContainsKey(itemCode))
                    gridTotals[itemCode] += qty;
                else
                    gridTotals.Add(itemCode, qty);
            }

            foreach (var entry in gridTotals)
            {
                string itemCode = entry.Key;
                int totalRequestedInInvoice = entry.Value;

                var item = db.Items.SingleOrDefault(x => x.Code == itemCode);

                if (item != null)
                {
                    int currentStockQty = db.PH_Stocks
                                            .Where(x => x.ItemID == item.ID)
                                            .Sum(x => (int?)x.Quantity) ?? 0;

                    if ((currentStockQty + totalRequestedInInvoice) > item.MaximumOrderLimit)
                    {
                        errorMessage = $"{txt_item}: {item.Name}\n" +
                                       $"{txt_Stock}: {currentStockQty}\n" +
                                       $"{txt_totalRequestedInInvoice}: {totalRequestedInInvoice}\n" +
                                       $"{txt_MaximumOrderLimit}: {item.MaximumOrderLimit}";
                        return false;
                    }
                }
            }

            return true;
        }
        #endregion

        #region CreateJournalEntry
        public void CreateJournalEntry(DAL.dbDataContext db, int invoiceID, decimal totalAmount, bool isCash, int? supplierID, int? cashAccID, int? inventoryAccID)
        {
            var entry = new DAL.Journal_Entry
            {
                EntryDate = DateTime.Now,
                ReferenceID = invoiceID,
                Description = $"مشتريات فاتورة رقم {invoiceID}"
            };
            db.Journal_Entries.InsertOnSubmit(entry);
            db.SubmitChanges();

            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
            {
                EntryID = entry.ID,
                AccountID = inventoryAccID ?? 0,
                Debit = totalAmount,
                Credit = 0
            });

            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
            {
                EntryID = entry.ID,
                AccountID = isCash ? (cashAccID ?? 0) : (supplierID ?? 0),
                Debit = 0,
                Credit = totalAmount
            });
            db.SubmitChanges();
        }
        #endregion
    }
}
