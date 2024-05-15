using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Models
{
    public class ItemColor:IEquatable<ItemColor>
    {
        [Key]
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public override bool Equals(object? obj) => (obj is null || !(obj is ItemColor)) ? false : Equals((ItemColor)obj);
        public bool Equals(ItemColor? other) => other is null ? false : ID.Equals(other.ID);
        public override int GetHashCode() => ID.GetHashCode();
    }
}
