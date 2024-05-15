using inventory.core.Application.store_usercase;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inventory.core.Models
{
    public class Item
    {
        [Key]
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public string? SKU { get; set; }
        public string? Details { get; set; }
        public bool Shortcut { get; set; }
        public bool Status { get; set; }
        public bool HasVariant { get; set; }
        public Guid? CompanyID { get; set; }
        public Guid? OriginID { get; set; }
        public string? Barcode { get; set; }
        public Guid? ColorID { get; set; }
        public Guid? SizeID { get; set; }
        public Guid? CategoryID { get; set; }
        public Guid? DefaultStore { get; set; }
        [ForeignKey(nameof(ColorID))]
        public virtual ItemColor? Color { get; set; }
        [ForeignKey(nameof(SizeID))]
        public virtual ItemSize? Size { get; set; }
        [ForeignKey(nameof(CompanyID))]
        public virtual Company? Company { get; set; }
        [ForeignKey(nameof(OriginID))]
        public virtual Origin? Origin { get; set; }
        [ForeignKey(nameof(DefaultStore))]
        public virtual Store? Store { get; set; }
        [ForeignKey(nameof(CategoryID))]
        public virtual Category? Category { get; set; }
        public ICollection<ItemUnit>? Units { get; set; }
    }
}
