using DevExpress.XtraScheduler.Outlook.Interop;
using inventory.core.Models;
using inventory.services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.ViewModels
{
    public class AddPurchaseViewModel
    {
        DateTime _purchaseInvoice = DateTime.Now;
        string? _purchaseCode;
        bool _postPaid = false;
        string? _details;
        private BindingList<PurchaseLine>? _lines;
        public BindingList<PurchaseLine>? Lines { get; set; }
        public BindingList<Item>? Items { get; set; }
        public BindingList<Store>? Stores { get; set; }
        public BindingList<ItemUnit>? Units { get; set; }

        public AddPurchaseViewModel()
        {
            using (AppDBContext _db = new AppDBContext())
            {
                this.Units = new BindingList<inventory.core.Models.ItemUnit>(_db?.ItemUnits.Include(n => n.Prices).Include(n => n.Unit).ToList() ?? new List<inventory.core.Models.ItemUnit>());
                this.Items = new BindingList<inventory.core.Models.Item>(_db?.Items.Include(n => n.Units)!.ThenInclude(n => n.Unit)?.ThenInclude(n => n.ItemUnits)!.ThenInclude(n => n.Prices)!.ThenInclude(n => n.PriceName).Include(n => n.Store)?.ToList() ?? new List<inventory.core.Models.Item>());
                this.Stores = new BindingList<Store>(_db.Stores.ToList());
            }
        }
        public BindingList<ItemUnit> GetItemUnits(PurchaseLine purchaseLine)
        {
            return new BindingList<ItemUnit>(purchaseLine.Item?.Units?.ToList() ?? new List<ItemUnit>());
        }

        public void SetDefualtItemUnit(PurchaseLine purchaseLine)
        {
            purchaseLine.ItemUnit = purchaseLine.Item?.Units?.FirstOrDefault() ?? new ItemUnit();
        }

         public void GetItem(PurchaseLine purchaseLine , string barcode)
        {
            purchaseLine.Item = Items?.FirstOrDefault(n => n.Units!.Any(m => m.BarCode == barcode)) ?? new Item();
        }

        public BindingList<Price> GetPrices(PurchaseLine purchaseLine)
        {
            return new BindingList<Price>( purchaseLine?.Item?.Units?.SelectMany(n => n.Prices!).ToList() ?? new List<Price>());
        }
    }
}
