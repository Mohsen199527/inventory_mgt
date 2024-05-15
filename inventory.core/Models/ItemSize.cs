using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class ItemSize:IEquatable<ItemSize>
    {
        [Key]
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public override bool Equals(object? obj) => (obj is null || !(obj is ItemSize)) ? false : Equals((ItemSize)obj);
        public bool Equals(ItemSize? other)=>(other is null)?false:ID.Equals(other.ID);
        public override int GetHashCode() => ID.GetHashCode();
    }
}
