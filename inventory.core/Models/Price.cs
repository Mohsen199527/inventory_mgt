using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inventory.core.Models
{

    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Price : INotifyPropertyChanged
    {
        private Guid id;
        private Guid priceNameID;
        private Guid itemUnitID;
        private double value;
        private double discount;
        private bool _default;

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

        public Guid PriceNameID
        {
            get => priceNameID;
            set
            {
                if (priceNameID != value)
                {
                    priceNameID = value;
                    OnPropertyChanged(nameof(PriceNameID));
                }
            }
        }

        public Guid ItemUnitID
        {
            get => itemUnitID;
            set
            {
                if (itemUnitID != value)
                {
                    itemUnitID = value;
                    OnPropertyChanged(nameof(ItemUnitID));
                }
            }
        }

        public double Value
        {
            get => value;
            set
            {
                if (this.value != value)
                {
                    this.value = value;
                    OnPropertyChanged(nameof(Value));
                    OnPropertyChanged(nameof(DiscountedPrice)); // Notify DiscountedPrice change as Value changes
                }
            }
        }

        public double Discount
        {
            get => discount;
            set
            {
                if (discount != value)
                {
                    discount = value;
                    OnPropertyChanged(nameof(Discount));
                    OnPropertyChanged(nameof(DiscountedPrice)); // Notify DiscountedPrice change as Discount changes
                }
            }
        }

        public bool Default
        {
            get => _default;
            set
            {
                if (_default != value)
                {
                    _default = value;
                    OnPropertyChanged(nameof(Default));
                }
            }
        }

        public double DiscountedPrice => Value - Discount;

        [ForeignKey("ItemUnitID")]
        public virtual ItemUnit? ItemUnit { get; set; }

        [ForeignKey("PriceNameID")]
        public virtual PriceName? PriceName { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }


    //public class Price
    //{
    //    [Key]
    //    public Guid ID { get; set; }
    //    public string? PriceName { get; set; }
    //    public Guid ItemUnitID { get; set; }
    //    public double Value { get; set; }
    //    public double Discount { get; set; }
    //    public bool Default { get; set; }
    //    public double DiscountedPrice => Value - Discount;
    //    [ForeignKey("ItemUnitID")]
    //    public virtual ItemUnit? ItemUnit { get; set; } 
    //}
}
