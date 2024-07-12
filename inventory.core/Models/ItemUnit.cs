namespace inventory.core.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public class ItemUnit : INotifyPropertyChanged, IEquatable<ItemUnit?>
    {
        private Guid id;
        private Guid itemID;
        private Guid unitID;
        private string? barCode;
        private double factor;
        private ICollection<Price>? prices;

        [Key]
        public Guid ID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public Guid ItemID
        {
            get => itemID;
            set
            {
                if (itemID != value)
                {
                    itemID = value;
                    OnPropertyChanged(nameof(ItemID));
                }
            }
        }

        public Guid UnitID
        {
            get => unitID;
            set
            {
                if (unitID != value)
                {
                    unitID = value;
                    OnPropertyChanged(nameof(UnitID));
                }
            }
        }

        public string? BarCode
        {
            get => barCode;
            set
            {
                if (barCode != value)
                {
                    barCode = value;
                    OnPropertyChanged(nameof(BarCode));
                }
            }
        }

        public double Factor
        {
            get => factor;
            set
            {
                if (factor != value)
                {
                    factor = value;
                    OnPropertyChanged(nameof(Factor));
                }
            }
        }

        [ForeignKey("ItemID")]
        public virtual Item? Item { get; set; }

        [ForeignKey("UnitID")]
        public virtual Unit? Unit { get; set; }

        public ICollection<Price>? Prices
        {
            get
            {
                if (prices is null)
                {
                    prices = new List<Price>() { new Price() { Default = true } };
                }
                return prices;
            }
            set
            {
                if (prices != value)
                {
                    prices = value;
                    OnPropertyChanged(nameof(Prices));
                }
            }
        }
        private Price? defaultPrice;
        [NotMapped]
       // public Price? DefaultPrice => Prices?.FirstOrDefault(_ => _.Default == true) ?? new Price();
        public Price? DefaultPrice
        {
            get
            {
                if (defaultPrice is null)
                {
                    defaultPrice = Prices?.FirstOrDefault(_ => _.Default == true) ?? new Price();
                }
                return defaultPrice;
            }
            set
            {
                defaultPrice = value;
            }
        }
        public string? UnitName => Unit?.Name;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ItemUnit);
        }

        public bool Equals(ItemUnit? other)
        {
            return other is not null &&
                   EqualityComparer<ICollection<Price>?>.Default.Equals(prices, other.prices) &&
                   ID.Equals(other.ID) &&
                   ItemID.Equals(other.ItemID) &&
                   UnitID.Equals(other.UnitID) &&
                   BarCode == other.BarCode &&
                   Factor == other.Factor &&
                   EqualityComparer<Item?>.Default.Equals(Item, other.Item) &&
                   EqualityComparer<Unit?>.Default.Equals(Unit, other.Unit) &&
                   EqualityComparer<ICollection<Price>?>.Default.Equals(Prices, other.Prices) &&
                   EqualityComparer<Price?>.Default.Equals(DefaultPrice, other.DefaultPrice) &&
                   UnitName == other.UnitName;
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(ID);
            hash.Add(ItemID);
            hash.Add(UnitID);
            hash.Add(BarCode);
            hash.Add(Factor);
            hash.Add(Item);
            hash.Add(Unit);
            hash.Add(Prices);
            hash.Add(DefaultPrice);
            hash.Add(UnitName);
            return hash.ToHashCode();
        }

        public ItemUnit()
        {
            //Prices = new List<Price>() { new Price() { Default = true } } ;
            //Unit = new Unit();
        }

        public static bool operator ==(ItemUnit? left, ItemUnit? right)
        {
            return EqualityComparer<ItemUnit>.Default.Equals(left, right);
        }

        public static bool operator !=(ItemUnit? left, ItemUnit? right)
        {
            return !(left == right);
        }
    }





    //public class ItemUnit
    //{
    //    [Key]
    //    public Guid ID { get; set; }
    //    public Guid ItemID { get; set; }
    //    public Guid UnitID { get; set; }
    //    public string? BarCode { get; set; }
    //    public double Factor { get; set; }
    //    [ForeignKey("ItemID")]
    //    public virtual Item? Item { get; set; }
    //    [ForeignKey("UnitID")]
    //    public virtual Unit? Unit { get; set; }
    //    public ICollection<Price>? Prices { get; set; } = new List<Price>();
    //    public Price? DefaultPrice => Prices?.FirstOrDefault(_ => _.Default == true) ?? new Price();
    //    public string? UnitName => Unit?.Name;

    //    public static bool operator ==(ItemUnit? left, ItemUnit? right)
    //    {
    //        return EqualityComparer<ItemUnit>.Default.Equals(left, right);
    //    }

    //    public static bool operator !=(ItemUnit? left, ItemUnit? right)
    //    {
    //        return !(left == right);
    //    }
    //}
}
