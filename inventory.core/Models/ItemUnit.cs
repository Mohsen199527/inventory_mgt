namespace inventory.core.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public class ItemUnit : INotifyPropertyChanged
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
            {   if (prices is null) 
                {
                   prices =  new List<Price>() { new Price() { Default = true } };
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

        public Price? DefaultPrice => Prices?.FirstOrDefault(_ => _.Default == true) ?? new Price();

        public string? UnitName => Unit?.Name;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ItemUnit()
        {
            //Prices = new List<Price>() { new Price() { Default = true } } ;
        }

    }





    //public class ItemUnit
    //{
    //    [Key]
    //    public Guid ID { get; set; }
    //    public Guid ItemID { get; set; }
    //    public Guid UnitID { get; set; }
    //    public string? BarCode { get; set; }
    //    public double Facotr { get; set; }
    //    [ForeignKey("ItemID")]
    //    public virtual Item? Item { get; set; }
    //    [ForeignKey("UnitID")]
    //    public virtual Unit? Unit { get; set; }
    //    public Collection<Price>? Prices { get; set; }
    //    public Price? DefaultPrice => Prices?.FirstOrDefault(_ => _.Default == true) ??new Price();
    //    public string? UnitName => Unit?.Name;
    //}
}
