using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Core.Service.MakeTextBoxNumber;
using static system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Model.SaleModel;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.invoiceSales.Model
{
    internal class sales_DB
    {
        DAL.Sale_invoice _Sale_invoice;
        DAL.sale_invoice_detail _sale_invoice_detail;

        #region Controls
        private void GetInvoiceDataFromControls(salesControls controls)
        {
            _Sale_invoice.InternalSequence = controls.txt_invoceNumber.Texts;

            _Sale_invoice.ExchangeRate =Convert.ToInt32( controls.txt_ExchangeRate.Texts);
            _Sale_invoice.TotalValue = Convert.ToInt32(controls.TotalValue.Texts);
            _Sale_invoice.TotalAfterDiscount = Convert.ToInt32(controls.TotalAfterDiscount.Texts);
            _Sale_invoice.Note = controls.txt_Note.Texts;

            _Sale_invoice.WharehouseGroup = controls.combo_Warehouse.Text;
            _Sale_invoice.wharehouse = controls.combo_Warehouse.Text;
            _Sale_invoice.debititAccount = controls.combo_Box.Text;
            _Sale_invoice.SaleCurrency = controls.combo_Selling_currency.Text;
            _Sale_invoice.customerName = controls.combo_customer.Text;
            _Sale_invoice.invoiceType = controls.combo_invoice_type.Text;
            _Sale_invoice.InvoiceDate = controls.dateTime_invocie_create.Value;
        }
        private void SetInvoiceDataToControls(salesControls controls)
        {
            controls.txt_invoceNumber.Texts = _Sale_invoice.InternalSequence;
            controls.txt_Note.Texts = _Sale_invoice.Note;
            controls.txt_ExchangeRate.Texts = _Sale_invoice.ExchangeRate.ToString();
            controls.TotalValue.Texts = _Sale_invoice.TotalValue.ToString();
            controls.TotalAfterDiscount.Texts = _Sale_invoice.TotalAfterDiscount.ToString();
            controls.combo_Warehouse.Text = _Sale_invoice.wharehouse;
            controls.combo_Warehouse.Text = _Sale_invoice.WharehouseGroup;
            controls.combo_Box.Text = _Sale_invoice.debititAccount;
            controls.combo_Selling_currency.Text = _Sale_invoice.SaleCurrency;
            controls.combo_customer.Text = _Sale_invoice.customerName;
            controls.combo_invoice_type.Text = _Sale_invoice.invoiceType;
           // controls.dateTime_invocie_create.Value = _Sale_invoice.InvoiceDate.Value;
        }
        private void GetControlDetailInvoice(DataGridView dgv, DAL.dbDataContext db)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                var detail = new DAL.sale_invoice_detail();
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

                detail.sale_invoice_ID = _Sale_invoice.ID;

                db.sale_invoice_details.InsertOnSubmit(detail);
            }
        }
        #endregion

        #region save /new

        public void Save(salesControls controls, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                var customer = db.CustomerTables.FirstOrDefault(c => c.Name == controls.combo_customer.Text);
                int? customerAccID = customer?.AccountID;

                var cashBox = db.Drawers.FirstOrDefault(d => d.Name == controls.combo_Box.Text);
                int? cashAccID = cashBox?.AccountID;

                var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.combo_Warehouse.Text);
                int? inventoryAccID = warehouse?.AccountID;

                bool isCash = controls.combo_invoice_type.Text == "بيع نقد";

                if (_Sale_invoice.ID == 0)
                {
                    db.Sale_invoices.InsertOnSubmit(_Sale_invoice);
                }
                else
                {
                    _Sale_invoice = db.Sale_invoices.Single(x => x.ID == _Sale_invoice.ID);

                    ReturnStockBeforeUpdate(db, _Sale_invoice.ID, controls);

                    var oldDetails = db.sale_invoice_details.Where(x => x.sale_invoice_ID == _Sale_invoice.ID);
                    db.sale_invoice_details.DeleteAllOnSubmit(oldDetails);
                    
                    var oldEntries = db.Journal_Entries.Where(e => e.ReferenceID == _Sale_invoice.ID);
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

                UpdateStockForSales(dgv, db, controls);
                db.SubmitChanges();

                decimal totalAmount = Convert.ToDecimal(controls.TotalAfterDiscount.Texts);
                CreateJournalEntry(db, _Sale_invoice.ID, totalAmount, isCash, customerAccID, cashAccID, inventoryAccID);

                dgv.Rows.Clear();
                new OkSave().ShowDialog();
            }
        }
        public void New(salesControls controls)
        {
            _Sale_invoice = new DAL.Sale_invoice {
                InternalSequence= GetMaxNumber() ,
                ExchangeRate=1
            };
            SetInvoiceDataToControls(controls);

        }
        private void ReturnStockBeforeUpdate(DAL.dbDataContext db, int invoiceId, salesControls controls)
        {
            var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.combo_Warehouse.Text);
            if (warehouse == null) return;
            int? warehouseID = warehouse.ID;

            var oldDetails = db.sale_invoice_details.Where(d => d.sale_invoice_ID == invoiceId).ToList();

            foreach (var detail in oldDetails)
            {
                if (detail.itemID.HasValue && !string.IsNullOrEmpty(detail.ExpiryDate))
                {
                    var stockEntry = db.PH_Stocks.FirstOrDefault(s =>
                        s.ItemID == detail.itemID.Value &&
                        s.WarehouseID == warehouseID &&
                        s.ExpiryDate == detail.ExpiryDate);

                    if (stockEntry != null)
                    {
                        stockEntry.Quantity += detail.Quantity; 
                    }
                    else
                    {
                        db.PH_Stocks.InsertOnSubmit(new DAL.PH_Stock
                        {
                            ItemID = detail.itemID.Value,
                            WarehouseID = warehouseID,
                            ExpiryDate = detail.ExpiryDate,
                            Quantity = detail.Quantity.Value
                        });
                    }
                }
            }
        }
        #endregion

        #region ComboBox
        public void SelectedComboBox(salesControls units)
        {
            using (var db = new DAL.dbDataContext())
            {
                BindCombo(units.Warehouse_group, db.Pharma_Infos.Select(c => new { c.ID, c.PharmaName }).ToList(), "PharmaName", "ID");
                BindCombo(units.combo_Warehouse, db.Warehouse_tabels.Select(c => new { c.ID, c.nameAr }).ToList(), "nameAr", "ID");
                BindCombo(units.combo_Selling_currency, db.Currency_tabels.Select(c => new { c.ID, c.NameAr }).ToList(), "NameAr", "ID");

                BindCombo(units.combo_customer, db.CustomerTables.Select(c => new { c.ID, c.Name }).ToList(), "Name", "ID");

                var list1 = db.CustomerTables
              .Select(c => new { c.ID, c.Name });
                var list2 = db.Drawers
              .Select(a => new { ID = a.ID, a.Name });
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

        #region MaxNumberCode
        private string GetMaxNumber()
        {
            string maxcode;
            using (var db = new DAL.dbDataContext())
            {
                maxcode = db.Sale_invoices.Select(x => x.InternalSequence).Max();
            }
            return GetNextNumberCode.GetNextNumber(maxcode, "1");
        }
        #endregion

        #region getItemToDatagrid
        public void getItemToDatagrid(int itemID, DataGridViewRow row)
        {
            using (var db = new DAL.dbDataContext())
            {
                var itemData = db.Items
                              .Where(i => i.ID == itemID)
                              .Select(i => new
                              {
                                //  ItemID = i.ID,
                                  ItemName = i.Name,
                                  Item_Column = i.Item_Column,
                                  Item_Row = i.Item_Row,
                                  code = i.Code
                              })
                              .FirstOrDefault();

                if (itemData != null)
                {
                    row.Cells["ItemName"].Value = itemData.ItemName;
                    row.Cells["code"].Value = itemData.code;
                    row.Cells["Item_Column"].Value = itemData.Item_Column;
                    row.Cells["Item_Row"].Value = itemData.Item_Row;
                }
            }
        }
        private void UpdateStockForSales(DataGridView dgv, DAL.dbDataContext db, salesControls controls)
        {
            var warehouse = db.Warehouse_tabels.FirstOrDefault(w => w.nameAr == controls.combo_Warehouse.Text);
            int? warehouseID = warehouse?.ID;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                string itemCode = row.Cells["code"].Value?.ToString();
                string expiryDate = row.Cells["ExpiryDate"].Value?.ToString(); 
                var item = db.Items.SingleOrDefault(x => x.Code == itemCode);

                if (item != null && !string.IsNullOrEmpty(expiryDate))
                {
                    int qtyToDeduct = Convert.ToInt32(row.Cells["Quantity"].Value);

                    var stockEntry = db.PH_Stocks.FirstOrDefault(s =>
                        s.ItemID == item.ID &&
                        s.WarehouseID == warehouseID &&
                        s.ExpiryDate == expiryDate);

                    if (stockEntry != null)
                    {
                        stockEntry.Quantity -= qtyToDeduct;
                    }
                    else
                    {
                        // في حال لم يتم العثور على تاريخ الانتهاء المحدد في المخزن
                        // يمكن التعامل معها كخطأ أو خصم من سجل آخر حسب سياسة النظام
                    }
                }
            }
        }

        #endregion

        #region CreateJournalEntry
        public void CreateJournalEntry(DAL.dbDataContext db, int invoiceID, decimal totalAmount, bool isCash, int? customerAccID, int? cashAccID, int? salesAccID)
        {
            var entry = new DAL.Journal_Entry
            {
                EntryDate = DateTime.Now,
                ReferenceID = invoiceID,
                Description = $"مبيعات فاتورة رقم {invoiceID}"
            };
            db.Journal_Entries.InsertOnSubmit(entry);
            db.SubmitChanges();

            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
            {
                EntryID = entry.ID,
                AccountID = isCash ? (cashAccID ?? 0) : (customerAccID ?? 0),
                Debit = totalAmount,
                Credit = 0
            });

            db.Journal_Details.InsertOnSubmit(new DAL.Journal_Detail
            {
                EntryID = entry.ID,
                AccountID = salesAccID ?? 0,
                Debit = 0,
                Credit = totalAmount
            });

            db.SubmitChanges();
        }
        #endregion
        #region searchinvoice

        public void GetInvoiceByNumber(string invoiceNumber, salesControls controls, DataGridView dgv)
        {
            using (var db = new DAL.dbDataContext())
            {
                _Sale_invoice = db.Sale_invoices.FirstOrDefault(inv => inv.InternalSequence == invoiceNumber);

                if (_Sale_invoice != null)
                {
                    SetInvoiceDataToControls(controls);

                    var invoiceDetails = db.sale_invoice_details
                                           .Where(det => det.sale_invoice_ID == _Sale_invoice.ID)
                                           .ToList();

                    dgv.Rows.Clear();

                    foreach (var detail in invoiceDetails)
                    {
                        var item = db.Items.FirstOrDefault(i => i.ID == detail.itemID);
                        if (item != null)
                        {
                            int rowIndex = dgv.Rows.Add();
                            DataGridViewRow row = dgv.Rows[rowIndex];

                            row.Cells["code"].Value = item.Code;
                            row.Cells["ItemName"].Value = item.Name;
                            row.Cells["Unity"].Value = detail.unit;
                            row.Cells["Quantity"].Value = detail.Quantity;
                            row.Cells["price"].Value = detail.UnitPrice;
                            row.Cells["ExpiryDate"].Value = detail.ExpiryDate;
                            row.Cells["total"].Value = detail.total;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("لم يتم العثور على الفاتورة بهذا الرقم.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        #endregion

    }
}
