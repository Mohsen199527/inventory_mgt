using inventory.core.Models;
using inventory.services;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using inventory.core.Application.purchase_usercase;
using inventory.core.Application.price_usercase;
using inventory_mgt.Extensions;

namespace inventory_mgt.ViewModels
{
    public class AddPurchaseViewModel:INotifyPropertyChanged
    {
        private readonly PurchaseServices services = new PurchaseServices(new PurchaseService());
        private readonly PriceServices priceService = new PriceServices(new PriceService());
        DateTime _purchaseInvoice = DateTime.Now;
        string? _purchaseCode;
        bool _postPaid = false;
        string? _details;

        public DateTime PurchaseInvoice
        {
            get => _purchaseInvoice;
            set
            {
                if (_purchaseInvoice != value)
                {
                    _purchaseInvoice = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? PurchaseCode
        {
            get => _purchaseCode;
            set
            {
                if (_purchaseCode != value)
                {
                    _purchaseCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool PostPaid
        {
            get => _postPaid;
            set
            {
                if (_postPaid != value)
                {
                    _postPaid = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Details
        {
            get => _details;
            set
            {
                if (_details != value)
                {
                    _details = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



        private BindingList<PurchaseLine>? _lines;
        public BindingList<PurchaseLine>? Lines
        {
            get
            {
                return _lines;
            }
            set
            {
                if (_lines != value)
                {
                    _lines = value;
                    OnPropertyChanged();
                }
            }
        }
        private BindingList<Item>? _items;
        public BindingList<Item>? Items
        {
            get
            {
                return _items;
            }
            set
            {
                if (_items != value)
                {
                    _items = value;
                    OnPropertyChanged();
                }
            }
        }
        private BindingList<Store>? _stores;
        public BindingList<Store>? Stores 
        {
            get
            {
                return _stores;
            }
            set
            {
                if (_stores != value)
                {
                    _stores = value;
                    OnPropertyChanged();
                }
            }
        }
        private BindingList<ItemUnit>? _unit;
        public BindingList<ItemUnit>? Units
        {
            get
            {
                return _unit;
            }
            set
            {
                if (_unit != value)
                {
                    _unit = value;
                    OnPropertyChanged();
                }
            }
        }
        private BindingList<PurchaseLine>? _purchaseLines;
        public BindingList<PurchaseLine>? PurchaseLines
        {
            get
            {
                return _purchaseLines;
            }
            set
            {
                if (_purchaseLines != value)
                {
                    _purchaseLines = value;
                    OnPropertyChanged();
                }
            }
        }

        public AddPurchaseViewModel()
        {
            LoadDataAsync();
        }

        private void LoadDataAsync()
        {
            Task.Run(() =>
            {
                PurchaseLines = new();
                var _db = new AppDBContext();
                Units = new BindingList<ItemUnit>( _db.ItemUnits.Include(n => n.Prices).Include(n => n.Unit).ToList() ?? new List<ItemUnit>());
                Items = new BindingList<Item>(_db.Items?.
                    Include(n => n.Units)!.
                    ThenInclude(n => n.Unit)!.
                    ThenInclude(n => n.ItemUnits)!.
                    ThenInclude(n => n.Prices)!.
                    ThenInclude(n => n.PriceName).
                    Include(n => n.Store)?.
                    ToList() ?? new List<Item>());
                Stores = new BindingList<Store>(_db.Stores.ToList());
            });
        }

        public void Save()
        {
            this.
                IsNullPurchaseCode().
                IsEmptyPurchase().
                IsLinesHasStore();
            services.AddPurchase(new Purchase() 
            { 
                Code = this.PurchaseCode ,
                Details = this.Details ,
                InvoiceDate = this.PurchaseInvoice ,
                PostPaid = this.PostPaid ,                                                 
                PurchaseLines = this.PurchaseLines 
            });
            PurchaseLines?.ToList().ForEach(line =>
            {
                priceService.UpdatePrice(line?.ItemUnit?.Prices ?? new List<Price>());
            });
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
            if (Items?.Any(n => n.Units!.Any(m => m.BarCode == barcode))??false)
            {
                purchaseLine.Item = Items?.FirstOrDefault(n => n.Units!.Any(m => m.BarCode == barcode));
                SetDefualtItemUnit(purchaseLine);
            }
        }

        public BindingList<Price> GetPrices(PurchaseLine purchaseLine)
        {
            return new BindingList<Price>( purchaseLine?.Item?.Units?.SelectMany(n => n.Prices!).ToList() ?? new List<Price>());
        }
    }
}
