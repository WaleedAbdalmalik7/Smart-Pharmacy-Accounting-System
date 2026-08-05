using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm.InvoicePurchase.ItemSearch.model
{
    internal class searchItems_DB
    {
        public void SelectedData(DataGridView gridView)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = from items in db.Items
                           join unitItems in db.ItemUnits
                           on items.ID equals unitItems.itemID
                           select new
                           {
                               items.ID,
                               Item_Name = items.Name,
                               Code = items.Code,
                               Unit = unitItems.UnitName,
                               SalePrice = unitItems.itemPrcie,
                               lowPrice = unitItems.LowestSellingPrice,
                               HighPrice = unitItems.HighestSellingPrice,
                               Column = items.Item_Column,
                               row = items.Item_Row,
                               MaxOrderQuantity = items.MaximumOrderLimit,
                               Balance = db.PH_Stocks
                                      .Where(s => s.ItemID == items.ID)
                                      .Sum(s => (int?)s.Quantity) ?? 0
                           };

                gridView.AutoGenerateColumns = false;
                gridView.DataSource = data.ToList();
            }
            
        }
        public void SearchData(DataGridView gridView, string keyword)
        {
            using (var db = new DAL.dbDataContext())
            {
                var data = from items in db.Items
                           join unitItems in db.ItemUnits
                           on items.ID equals unitItems.itemID
                           where items.Name.Contains(keyword)||
                           items.Code.Contains(keyword)||
                           unitItems.UnitName.Contains(keyword)
                           select new
                           {
                               items.ID,
                               Item_Name = items.Name,
                               Code = items.Code,
                               Unit = unitItems.UnitName,
                               SalePrice = unitItems.itemPrcie,
                               lowPrice = unitItems.LowestSellingPrice,
                               HighPrice = unitItems.HighestSellingPrice,
                               Column = items.Item_Column,
                               row = items.Item_Row,
                               MaxOrderQuantity = items.MaximumOrderLimit,
                               Balance = db.PH_Stocks
                                      .Where(s => s.ItemID == items.ID)
                                      .Sum(s => (int?)s.Quantity) ?? 0
                           };
                gridView.AutoGenerateColumns = false;
                gridView.DataSource = data.ToList();
            }
           
        }
    }
}
