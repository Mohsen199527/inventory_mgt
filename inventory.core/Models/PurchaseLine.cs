using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Models
{
    public class PurchaseLine : INotifyPropertyChanged, IEquatable<PurchaseLine?>
    {
        private Guid _id;
        private Guid _purchaseId;
        private Guid _itemUnitId;
        private Guid _itemID;
        private decimal _quantity = 1;
        private decimal _price;
        private decimal _discount;
        private Guid _storeId;
        private DateTime _expireDate;
        private ItemUnit? _itemUnit;
        private Item? _item;
        private Purchase? _purchase;
        private Store? _store;

        [Key]
        public Guid ID
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public Guid PurchaseID
        {
            get => _purchaseId;
            set => SetProperty(ref _purchaseId, value);
        }

        public virtual Guid ItemUnitID
        {
            get => _itemUnitId;
            set => SetProperty(ref _itemUnitId, value);
        }

        public decimal Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        public decimal Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public decimal Discount
        {
            get => _discount;
            set => SetProperty(ref _discount, value);
        }

        public Guid StoreID
        {
            get => _storeId;
            set => SetProperty(ref _storeId, value);
        }

        public DateTime ExpireDate
        {
            get => _expireDate;
            set => SetProperty(ref _expireDate, value);
        }

        [ForeignKey(nameof(ItemUnitID))]
        public virtual ItemUnit? ItemUnit
        {
            get => _itemUnit;
            set => SetProperty(ref _itemUnit, value);
        }
        [ForeignKey(nameof(ItemID))]
        public virtual Item? Item
        {
            get => _item;
            set => SetProperty(ref _item, value);
        }

        public virtual Guid ItemID
        {
            get => _itemID;
            set => SetProperty(ref _itemID, value);
        }

        [ForeignKey(nameof(PurchaseID))]
        public virtual Purchase? Purchase
        {
            get => _purchase;
            set => SetProperty(ref _purchase, value);
        }

        [ForeignKey(nameof(StoreID))]
        public virtual Store? Store
        {
            get => _store;
            set => SetProperty(ref _store, value);
        }

        public PurchaseLine()
        {
            //this.ItemUnit = new();
            //this.ItemUnit.Item = new();
            //this.Store = new();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null!)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as PurchaseLine);
        }

        public bool Equals(PurchaseLine? other)
        {
            return other is not null &&
                   EqualityComparer<ItemUnit?>.Default.Equals(_itemUnit, other._itemUnit) &&
                   EqualityComparer<Purchase?>.Default.Equals(_purchase, other._purchase) &&
                   EqualityComparer<Store?>.Default.Equals(_store, other._store) &&
                   ID.Equals(other.ID) &&
                   PurchaseID.Equals(other.PurchaseID) &&
                   ItemUnitID.Equals(other.ItemUnitID) &&
                   Quantity == other.Quantity &&
                   Price == other.Price &&
                   Discount == other.Discount &&
                   StoreID.Equals(other.StoreID) &&
                   ExpireDate == other.ExpireDate &&
                   EqualityComparer<ItemUnit?>.Default.Equals(ItemUnit, other.ItemUnit) &&
                   ItemID.Equals(other.ItemID) &&
                   EqualityComparer<Purchase?>.Default.Equals(Purchase, other.Purchase) &&
                   EqualityComparer<Store?>.Default.Equals(Store, other.Store);
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(ID);
            hash.Add(PurchaseID);
            hash.Add(ItemUnitID);
            hash.Add(Quantity);
            hash.Add(Price);
            hash.Add(Discount);
            hash.Add(StoreID);
            hash.Add(ExpireDate);
            hash.Add(ItemUnit);
            hash.Add(ItemID);
            hash.Add(Purchase);
            hash.Add(Store);
            return hash.ToHashCode();
        }

        public static bool operator ==(PurchaseLine? left, PurchaseLine? right)
        {
            return EqualityComparer<PurchaseLine>.Default.Equals(left, right);
        }

        public static bool operator !=(PurchaseLine? left, PurchaseLine? right)
        {
            return !(left == right);
        }
    }
}
