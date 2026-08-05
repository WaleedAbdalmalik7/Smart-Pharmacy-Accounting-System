using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.Service.ShowAllDailogWindow;
using system_optemos.Feature.InventoryOperations.Presentation.view.dailogForm;
using system_optemos.NewFolder1;
using system_optemos.NewFolder2;

namespace system_optemos.Feature.InventoryOperations.Presentation.view.InventoryOperationsPanel
{
    public partial class Inventory_operations_pamel : Form
    {
        public Inventory_operations_pamel()
        {
            InitializeComponent();
            ShowAllDailogWindow.RegisterFlowItemClick(this);
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
        }
        private void ApplyTheme()
        {
            ThemeApplier.ControlPanel(flowLayoutPanel1);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
        }

        private void btnOpening_balances_items_Click(object sender, EventArgs e)
        {
            //openingBalancesItems _openingBalancesItems = new openingBalancesItems();
            //_openingBalancesItems.ShowDialog();
        }

        private void btnPurchase_Invoices_Click(object sender, EventArgs e)
        {
            //InvoicePurchase _InvoicePurchase=new InvoicePurchase();
            //_InvoicePurchase.ShowDialog();
        }

        private void btnSales_Invoices_Click(object sender, EventArgs e)
        {
            //invoiceSales _invoiceSales = new invoiceSales();
            //_invoiceSales.ShowDialog();
        }

        private void btnWarehouse_exchange_order_Click(object sender, EventArgs e)
        {
            //StorOrder _StorOrder = new StorOrder();
            //_StorOrder.ShowDialog();    
        }

        private void btnWarehouse_supply_order_Click(object sender, EventArgs e)
        {
            //StorSupplyOrder _StorSupplyOrder = new StorSupplyOrder();
            //_StorSupplyOrder.ShowDialog();
        }

        private void btndamaged_goods_Click(object sender, EventArgs e)
        {
            //Damaged_items_entry _Damaged_items_entry = new Damaged_items_entry();
            //_Damaged_items_entry.ShowDialog();
        }

        private void btnWarehouse_order_Click(object sender, EventArgs e)
        {
            //Expired_Items_Entry_Screen _Expired_Items_Entry_Screen = new Expired_Items_Entry_Screen();
            //_Expired_Items_Entry_Screen.ShowDialog();
        }

        private void btnInventory_adjustments_Click(object sender, EventArgs e)
        {
            //inventory_adjustments _inventory_adjustments = new inventory_adjustments();
            //_inventory_adjustments.ShowDialog();
        }

        private void btnReturn_purchases_Click(object sender, EventArgs e)
        {
            //purchase_returns _purchase_returns = new purchase_returns();
            //_purchase_returns.ShowDialog();
        }

        private void btnSales_return_Click(object sender, EventArgs e)
        {
            //SalesReturns _SalesReturns = new SalesReturns();
            //_SalesReturns.ShowDialog();
        }

        private void btnRegister_Order_Click(object sender, EventArgs e)
        {
            //NewOrder _NewOrder = new NewOrder();
            //_NewOrder.ShowDialog();
        }

        private void btnFree_invoices_Click(object sender, EventArgs e)
        {
            //Free_billing_screen _Free_billing_screen = new Free_billing_screen();
            //_Free_billing_screen.ShowDialog();
        }

        private void btnMake_price_offers_Click(object sender, EventArgs e)
        {
            //quotation_price_offer _quotation_price_offer = new quotation_price_offer();
            //_quotation_price_offer.ShowDialog();
        }

        private void btnCost_settlement_Click(object sender, EventArgs e)
        {
            //cost_adjustment _cost_adjustment = new cost_adjustment();
            //_cost_adjustment.ShowDialog();
        }

        private void btnTransfer_between_stores_Click(object sender, EventArgs e)
        {
            //TransBetweenWerhouse _TransBetweenWerhouse = new TransBetweenWerhouse();
            //_TransBetweenWerhouse.ShowDialog();
        }

        private void btnTransfer_to_anther_Warehouse_Click(object sender, EventArgs e)
        {
            //inventory_outward_transfer _inventory_outward_transfer = new inventory_outward_transfer();
            //_inventory_outward_transfer.ShowDialog();
        }

        private void btnTransfer_to_incoming_Warehouse_Click(object sender, EventArgs e)
        {
            //inventory_inward_transfer _inventory_inward_transfer = new inventory_inward_transfer();
            //_inventory_inward_transfer.ShowDialog();
        }

        private void btnTransfer_between_branches_Click(object sender, EventArgs e)
        {
            //inter_branch_transfer _inter_branch_transfer = new inter_branch_transfer();
            //_inter_branch_transfer.ShowDialog();
        }

        private void btnTransfer_order_between_branches_Click(object sender, EventArgs e)
        {
            //inter_branch_transfer_Order _inter_branch_transfer_Order = new inter_branch_transfer_Order();
            //_inter_branch_transfer_Order.ShowDialog();
        }

        private void btnIncoming_transfer_to_branch_Click(object sender, EventArgs e)
        {
            //Branch_Inward_ransfer _Branch_Inward_ransfer = new Branch_Inward_ransfer();
            //_Branch_Inward_ransfer.ShowDialog();
        }

        private void btnanther_transfer_to_branch_Click(object sender, EventArgs e)
        {

        }

        private void btnPhysical_inventory_Click(object sender, EventArgs e)
        {
            //InventoryCount _InventoryCount = new InventoryCount();
            //_InventoryCount.ShowDialog();
        }

        private void btnInstallation_of_items_Click(object sender, EventArgs e)
        {
            //Item_Composition _Item_Composition = new Item_Composition();
            //_Item_Composition.ShowDialog();
        }

        private void btnUninstall_item_Click(object sender, EventArgs e)
        {
            //Item_De_composition_Disassembly _Item_De_composition_Disassembly = new Item_De_composition_Disassembly();
            //_Item_De_composition_Disassembly.ShowDialog();
        }

        private void btnFreezing_specifications_product_Click(object sender, EventArgs e)
        {

        }
    }
}
