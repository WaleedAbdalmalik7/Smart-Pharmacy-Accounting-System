using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.SalesReturns.Model.returnSalesModel;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.SalesReturns.Model
{
    internal class returnSales_DB
    {
        DAL.SelasREturn_invoice _SelasREturn_invoice;

        #region Controls
        private void GetInvoiceDataFromControls(returnSalesControls controls)
        {
            _SelasREturn_invoice.InternalSequence = controls.txt_invoceNumber.Texts;

            _SelasREturn_invoice.ExchangeRate = Convert.ToInt32(controls.txt_ExchangeRate.Texts);
            _SelasREturn_invoice.TotalValue = Convert.ToInt32(controls.TotalValue.Texts);
            _SelasREturn_invoice.TotalAfterDiscount = Convert.ToInt32(controls.TotalAfterDiscount.Texts);
            _SelasREturn_invoice.Note = controls.txt_Note.Texts;

            _SelasREturn_invoice.WharehouseGroup = controls.Warehouse_group.Text;
            _SelasREturn_invoice.wharehouse = controls.combo_Warehouse.Text;
            _SelasREturn_invoice.debititAccount = controls.combo_Box.Text;
            _SelasREturn_invoice.SaleCurrency = controls.combo_Selling_currency.Text;
            _SelasREturn_invoice.customerName = controls.combo_customer.Text;
            _SelasREturn_invoice.invoiceType = controls.combo_invoice_type.Text;
            _SelasREturn_invoice.InvoiceDate = controls.dateTime_invocie_create.Value;
        }
        private void SetInvoiceDataToControls(returnSalesControls controls)
        {
            controls.txt_invoceNumber.Texts = _SelasREturn_invoice.InternalSequence;
            controls.txt_Note.Texts = _SelasREturn_invoice.Note;
            controls.txt_ExchangeRate.Texts = _SelasREturn_invoice.ExchangeRate.ToString();
            controls.TotalValue.Texts = _SelasREturn_invoice.TotalValue.ToString();
            controls.TotalAfterDiscount.Texts = _SelasREturn_invoice.TotalAfterDiscount.ToString();
            controls.combo_Warehouse.Text = _SelasREturn_invoice.wharehouse;
            controls.Warehouse_group.Text = _SelasREturn_invoice.WharehouseGroup;
            controls.combo_Box.Text = _SelasREturn_invoice.debititAccount;
            controls.combo_Selling_currency.Text = _SelasREturn_invoice.SaleCurrency;
            controls.combo_customer.Text = _SelasREturn_invoice.customerName;
            controls.combo_invoice_type.Text = _SelasREturn_invoice.invoiceType;
            // controls.dateTime_invocie_create.Value = _Sale_invoice.InvoiceDate.Value;
        }
        private void GetControlDetailInvoice(DataGridView dgv, DAL.dbDataContext db)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                var detail = new DAL.sales_Return_details_invoice();
                detail.unit = row.Cells["Unity"].Value?.ToString();
                string item_ID = row.Cells["code"].Value?.ToString();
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

                int.TryParse(row.Cells["price"].Value?.ToString(), out intVal);
                detail.UnitPrice = intVal;

                detail.ExpiryDate = row.Cells["ExpiryDate"].Value?.ToString() ?? "";

                int.TryParse(row.Cells["total"].Value?.ToString(), out intVal);
                detail.total = intVal;

                detail.saleReturn_invoice_ID = _SelasREturn_invoice.ID;

                db.sales_Return_details_invoices.InsertOnSubmit(detail);
            }
        }
        #endregion

        #region Save / New
        public void Save(returnSalesControls controls, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                var customer = db.CustomerTables.FirstOrDefault(c => c.Name == controls.combo_customer.Text);
                int? customerAccID = customer?.AccountID;

                var cashBox = db.Drawers.FirstOrDefault(d => d.Name == controls.combo_Box.Text);
                int? cashAccID = cashBox?.AccountID;

                var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.combo_Warehouse.Text);
                int? inventoryAccID = warehouse?.AccountID;

                bool isCash = controls.combo_invoice_type.Text == "مرتجع نقد";

                if (_SelasREturn_invoice.ID == 0)
                {
                    db.SelasREturn_invoices.InsertOnSubmit(_SelasREturn_invoice);
                }
                else
                {
                    _SelasREturn_invoice = db.SelasREturn_invoices.Single(x => x.ID == _SelasREturn_invoice.ID);

                    ReverseStockForReturn(db, _SelasREturn_invoice.ID, controls);

                    var oldDetails = db.sales_Return_details_invoices.Where(x => x.saleReturn_invoice_ID == _SelasREturn_invoice.ID);
                    db.sales_Return_details_invoices.DeleteAllOnSubmit(oldDetails);

                    var oldEntries = db.Journal_Entries.Where(e => e.ReferenceID == _SelasREturn_invoice.ID && e.Description.Contains("مرتجع"));
                    foreach (var entry in oldEntries)
                    {
                        var details = db.Journal_Details.Where(d => d.EntryID == entry.ID);
                        db.Journal_Details.DeleteAllOnSubmit(details);
                    }
                    db.Journal_Entries.DeleteAllOnSubmit(oldEntries);

                    db.SubmitChanges();
                }

                GetInvoiceDataFromControls(controls);
                db.SubmitChanges();

                GetControlDetailInvoice(dgv, db);
                db.SubmitChanges();

                AddStockForReturns(dgv, db, controls);
                db.SubmitChanges();

                decimal totalAmount = Convert.ToDecimal(controls.TotalAfterDiscount.Texts);
                CreateReturnJournalEntry(db, _SelasREturn_invoice.ID, totalAmount, isCash, customerAccID, cashAccID, inventoryAccID);

                dgv.Rows.Clear();
                new OkSave().ShowDialog();
            }
        }

        public void New(returnSalesControls controls)
        {
            _SelasREturn_invoice = new DAL.SelasREturn_invoice
            {
                InternalSequence = GetMaxNumber(),
                ExchangeRate = 1,
                InvoiceDate = DateTime.Now
            };
            SetInvoiceDataToControls(controls);
        }

        private void AddStockForReturns(DataGridView dgv, DAL.dbDataContext db, returnSalesControls controls)
        {
            var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.combo_Warehouse.Text);
            if (warehouse == null) return;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                string itemCode = row.Cells["code"].Value?.ToString();
                string expiryDate = row.Cells["ExpiryDate"].Value?.ToString();
                int qtyToAdd = Convert.ToInt32(row.Cells["Quantity"].Value);

                var item = db.Items.SingleOrDefault(x => x.Code == itemCode);
                if (item != null)
                {
                    var stockEntry = db.PH_Stocks.FirstOrDefault(s =>
                        s.ItemID == item.ID &&
                        s.WarehouseID == warehouse.ID &&
                        s.ExpiryDate == expiryDate);

                    if (stockEntry != null)
                        stockEntry.Quantity += qtyToAdd;
                    else
                        db.PH_Stocks.InsertOnSubmit(new DAL.PH_Stock { ItemID = item.ID, WarehouseID = warehouse.ID, ExpiryDate = expiryDate, Quantity = qtyToAdd });
                }
            }
        }

        private void ReverseStockForReturn(DAL.dbDataContext db, int returnInvoiceId, returnSalesControls controls)
        {
            var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.combo_Warehouse.Text);
            if (warehouse == null) return;

            var oldDetails = db.sales_Return_details_invoices.Where(d => d.saleReturn_invoice_ID == returnInvoiceId).ToList();
            foreach (var detail in oldDetails)
            {
                var stockEntry = db.PH_Stocks.FirstOrDefault(s => s.ItemID == detail.itemID && s.WarehouseID == warehouse.ID && s.ExpiryDate == detail.ExpiryDate);
                if (stockEntry != null) stockEntry.Quantity -= detail.Quantity;
            }
        }

        private void CreateReturnJournalEntry(DAL.dbDataContext db, int invoiceID, decimal totalAmount, bool isCash, int? customerAccID, int? cashAccID, int? inventoryAccID)
        {
            var entry = new DAL.Journal_Entry { EntryDate = DateTime.Now, ReferenceID = invoiceID, Description = $"مرتجع مبيعات فاتورة رقم {invoiceID}" };
            db.Journal_Entries.InsertOnSubmit(entry);
            db.SubmitChanges();

            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail { EntryID = entry.ID, AccountID = inventoryAccID ?? 0, Debit = totalAmount, Credit = 0 });
            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail { EntryID = entry.ID, AccountID = isCash ? (cashAccID ?? 0) : (customerAccID ?? 0), Debit = 0, Credit = totalAmount });

            db.SubmitChanges();
        }
        #endregion

        #region ComboBox
        private string GetMaxNumber()
        {
            using (var db = new DAL.dbDataContext())
            {
                var max = db.SelasREturn_invoices.Select(x => x.InternalSequence).Max();
                return system_optemos.Core.Service.MakeTextBoxNumber.GetNextNumberCode.GetNextNumber(max, "1");
            }
        }

        public void SelectedComboBox(returnSalesControls units)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(units.Warehouse_group, db.Pharma_Infos.Select(c => new { c.ID, c.PharmaName }).ToList(), "PharmaName", "ID");
                BindCombo(units.combo_Warehouse, db.Warehouse_tabels.Select(c => new { c.ID, c.nameAr }).ToList(), "nameAr", "ID");
                BindCombo(units.combo_Selling_currency, db.Currency_tabels.Select(c => new { c.ID, c.NameAr }).ToList(), "NameAr", "ID");
                BindCombo(units.combo_customer, db.CustomerTables.Select(c => new { c.ID, c.Name }).ToList(), "Name", "ID");

                var list1 = db.CustomerTables.Select(c => new { c.ID, c.Name });
                var list2 = db.Drawers.Select(a => new { ID = a.ID, a.Name });
                var combinedList = list1.Concat(list2).ToList();
                BindCombo(units.combo_Box, combinedList, "Name", "ID");
            }
        }

        private void BindCombo(ComboBox combo, object dataSource, string displayMember, string valueMember)
        {
            combo.DataSource = dataSource;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }
        #endregion
      
        public void LoadOriginalSalesInvoiceToReturn(string salesInvoiceNumber, returnSalesControls controls, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                var salesInv = db.Sale_invoices.FirstOrDefault(inv => inv.InternalSequence == salesInvoiceNumber);
                if (salesInv != null)
                {
                    controls.txt_invoceNumber.Texts = salesInv.InternalSequence;

                    controls.txt_ExchangeRate.Texts = salesInv.ExchangeRate.ToString();
                    controls.TotalValue.Texts = salesInv.TotalValue.ToString();
                    controls.TotalAfterDiscount.Texts = salesInv.TotalAfterDiscount.ToString();
                    controls.txt_Note.Texts = salesInv.Note;

                    controls.Warehouse_group.Text = salesInv.WharehouseGroup;
                    controls.combo_Warehouse.Text = salesInv.wharehouse;
                    controls.combo_Box.Text = salesInv.debititAccount;
                    controls.combo_Selling_currency.Text = salesInv.SaleCurrency;
                    controls.combo_customer.Text = salesInv.customerName;
                    controls.combo_invoice_type.Text = salesInv.invoiceType;

                    controls.dateTime_invocie_create.Value = salesInv.InvoiceDate.Value;


                    var details = db.sale_invoice_details.Where(d => d.sale_invoice_ID == salesInv.ID).ToList();
                    dgv.Rows.Clear();
                    foreach (var det in details)
                    {
                        var item = db.Items.FirstOrDefault(i => i.ID == det.itemID);
                        int rowIndex = dgv.Rows.Add();
                        dgv.Rows[rowIndex].Cells["code"].Value = item?.Code;
                        dgv.Rows[rowIndex].Cells["ItemName"].Value = item?.Name;
                        dgv.Rows[rowIndex].Cells["Unity"].Value = det.unit;
                        dgv.Rows[rowIndex].Cells["Quantity"].Value = det.Quantity; // يمكن للمستخدم تعديل الكمية المراد إرجاعها
                        dgv.Rows[rowIndex].Cells["price"].Value = det.UnitPrice;
                        dgv.Rows[rowIndex].Cells["ExpiryDate"].Value = det.ExpiryDate;
                        dgv.Rows[rowIndex].Cells["total"].Value = det.total;
                    }
                }
            }
        }
    }
}
