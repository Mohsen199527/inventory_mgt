using inventory.core.Application.item_usercase;
using inventory.core.Models;
using inventory.services;
using inventory_mgt.Extensions;
using System.ComponentModel;

namespace inventory_mgt.ViewModels
{
    public class AddItemViewModel : INotifyPropertyChanged, IBindableComponent
    {
        private readonly ItemServices servicses = new ItemServices(new ItemService());

        private string? _itemName;
        private string? _sku;
        private Category? _category;
        private Store? _defualtStore;
        private string? _details;
        private Origin? _origin;
        private Company? _company;
        private BindingList<ItemUnit>? _itemUnits;
        private string? _barcode;
        private ItemSize? _itemSize;
        private ItemColor? _itemColor;
        private bool _status;
        private bool _shortCut;
        private BindingList<Unit>? _units;
        private BindingList<PriceName>? _priceNames;
        private BindingList<Store>? _stores;
        private BindingList<Category>? _categories;
        private BindingList<ItemSize>? _itemsizes;
        private BindingList<ItemColor>? _itemcolors;
        private BindingList<Origin>? _origins;
        private BindingList<Company>? _companies;
        private bool _HasVariant;



        public string? ItemName
        {
            get { return _itemName; }
            set
            {
                if (_itemName != value)
                {
                    _itemName = value;
                    OnPropertyChanged(nameof(ItemName));
                }
            }
        }

        private bool Status
        {
            get
            {
                return _status;
            }
            set
            {
                if (value != _status)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        private bool ShortCut
        {
            get
            {
                return _shortCut;
            }
            set
            {
                if (value != _shortCut)
                {
                    _shortCut = value;
                    OnPropertyChanged(nameof(ShortCut));
                }
            }
        }

        public string? SKU
        {
            get { return _sku; }
            set
            {
                if (_sku != value)
                {
                    _sku = value;
                    OnPropertyChanged(nameof(SKU));
                }
            }
        }

        public string? BarCode
        {
            get 
            {
                return _barcode;
            }
            set 
            {
                if (_barcode != value)
                {
                    _barcode = value;
                    OnPropertyChanged(nameof(BarCode));
                }
            }
        }

        public Category? Category
        {
            get { return _category; }
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged(nameof(Category));
                }
            }
        }

        public Store? DefaultStore
        {
            get { return _defualtStore; }
            set
            {
                if (_defualtStore != value)
                {
                    _defualtStore = value;
                    OnPropertyChanged(nameof(DefaultStore));
                }
            }
        }
         
        public string? Details
        {
            get { return _details; }
            set
            {
                if (_details != value)
                {
                    _details = value;
                    OnPropertyChanged(nameof(Details));
                }
            }
        }

        public bool HasVariant
        {
            get { return _HasVariant; }
            set
            {
                if (_HasVariant != value)
                {
                    _HasVariant = value;
                    OnPropertyChanged(nameof(HasVariant));
                }
            }
        }

        public Origin? Origin
        {
            get { return _origin; }
            set
            {
                if (_origin != value)
                {
                    _origin = value;
                    OnPropertyChanged(nameof(Origin));
                }
            }
        }


        public Company? Company
        {
            get { return _company; }
            set
            {
                if (_company != value)
                {
                    _company = value;
                    OnPropertyChanged(nameof(Company));
                }
            }
        }

        public ItemColor? ItemColor
        {
            get { return _itemColor; }
            set
            {
                if (_itemColor != value)
                {
                    _itemColor = value;
                    OnPropertyChanged(nameof(Company));
                }
            }
        }

        public ItemSize? ItemSize
        {
            get { return _itemSize; }
            set
            {
                if (_itemSize != value)
                {
                    _itemSize = value;
                    OnPropertyChanged(nameof(ItemSize));
                }
            }
        }

        public BindingList<ItemUnit>? ItemUnits
        {
            get { return _itemUnits; }
            set
            {
                if (_itemUnits != value)
                {
                    _itemUnits = value;
                    OnPropertyChanged(nameof(ItemUnits));
                }
            }
        }
        
        public BindingList<Unit>? Units
        {
            get
            {
                return _units;
            }
            set
            {
                _units = value;
                OnPropertyChanged(nameof(Units));
            }
        }

        public BindingList<PriceName>? PriceNames
        {
            get
            {
                return _priceNames;
            }
            set
            {
                _priceNames = value;
                OnPropertyChanged(nameof(PriceNames));
            }
        }

        public BindingList<Store>? Stores
        {
            get
            {
                return _stores;
            }
            set
            {
                _stores = value;
                OnPropertyChanged(nameof(Stores));
            }
        }

        public BindingList<Category>? Categories
        {
            get
            {
                return _categories;
            }
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }


        public BindingList<ItemSize>? ItemSizes
        {
            get
            {
                return _itemsizes;
            }
            set
            {
                _itemsizes = value;
                OnPropertyChanged(nameof(ItemSizes));
            }
        }


        public BindingList<ItemColor>? ItemColors
        {
            get
            {
                return _itemcolors;
            }
            set
            {
                _itemcolors = value;
                OnPropertyChanged(nameof(ItemColors));
            }
        }

        public BindingList<Origin>? Origins
        {
            get
            {
                return _origins;
            }
            set
            {
                _origins = value;
                OnPropertyChanged(nameof(Origins));
            }
        }

        public BindingList<Company>? Companies
        {
            get
            {
                return _companies;
            }
            set
            {
                _companies = value;
                OnPropertyChanged(nameof(Companies));
            }
        }

        public AddItemViewModel()
        {
            using (AppDBContext _db = new AppDBContext())
            {
                this.Units = new BindingList<Unit>(_db.Units.ToList());
                this.PriceNames = new BindingList<PriceName>(_db.PriceNames.ToList());
                this.Stores = new BindingList<Store>(_db.Stores.ToList());
                this.Categories = new BindingList<Category>(_db.Categories.ToList());
                this.ItemSizes = new BindingList<ItemSize>(_db.ItemSizes.ToList());
                this.ItemColors = new BindingList<ItemColor>(_db.ItemColors.ToList());
                this.Companies = new BindingList<Company>(_db.Companies.ToList());
                this.Origins = new BindingList<Origin>(_db.Origins.ToList());
            }
            this.ItemUnits = new BindingList<ItemUnit>();
        }
        

        public void Save()
        {
            Item _item = new Item()
            {
                Units = this.ItemUnits,
                SKU = this.SKU,
                Status = this.Status,
                Shortcut = this.ShortCut,
                ColorID = this.ItemColor?.ID,
                CompanyID = this.Company?.ID,
                Barcode = this.BarCode,
                SizeID = this.ItemSize?.ID,
                OriginID = this.Origin?.ID,
                Name = this.ItemName,
                Details = this.Details,
                CategoryID = this.Category?.ID,
                DefaultStore = this.DefaultStore?.ID,
                HasVariant = this.HasVariant,
            };
            this.IsNullItemName().
                IsNullSKU().
                IsNullCategory().
                IsNullDefualtStore().
                IsNullItemUnit().
                CheckValidateOfVariant().
                IsDuplicateItem(_item).
                IsDuplicateItemUnit(_item);
            servicses.AddItem(_item);
        }

        public void CheckExistingUnit(Guid UnitID)
        {
            this.CheckExistingOfUnit(UnitID);
        }

        public bool Pricing(ItemUnit itemUnit , Guid PriceID)
        {
            if (this.CheckExistingOfPrice(itemUnit , PriceID))
            {
                this.RemoveDefaultForUnSelectPrices(itemUnit, PriceID)
                    .SetDefaultForSelectPrice(itemUnit, PriceID);
                return true;
            }
            return false;
        }

        public void Clear(Fields field)
        {
            switch (field)
            {
                case Fields.Category:
                    this.Category = null;
                    break;
                case Fields.Store:
                    this.DefaultStore = null;
                    break;
                case Fields.ItemSize:
                    this.ItemSize = null;
                    break;
                case Fields.ItemColor:
                    this.ItemColor = null;
                    break;
                case Fields.Origin:
                    this.Origin = null;
                    break;
                case Fields.Company:
                    this.Company = null;
                    break;
                default:
                    break;
            }
        }


        private BindingContext? bindingContext;
        private ControlBindingsCollection? dataBindings;

        [Browsable(false)]
        public BindingContext? BindingContext
        {
            get
            {
                if (bindingContext == null)
                {
                    bindingContext = new BindingContext();
                }
                return bindingContext;
            }
            set
            {
                bindingContext = value;
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ControlBindingsCollection? DataBindings
        {
            get
            {
                if (dataBindings == null)
                {
                    dataBindings = new ControlBindingsCollection(this);
                }
                return dataBindings;
            }
        }

        public ISite? Site { get; set; }
        public event EventHandler? Disposed;
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public enum Fields
        {
            Category = 1 , 
            Store = 2 ,
            ItemSize = 3 ,
            ItemColor = 4 , 
            Origin = 5 , 
            Company = 6 ,
        }

    }
}
