using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Models
{
    public class Origin:IEquatable<Origin>
    {
        [Key]
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public override bool Equals(object? obj) => (obj is null || !(obj is Origin)) ? false : Equals((Origin)obj);
        public bool Equals(Origin? other) => other is null ? false : ID.Equals(other.ID);
        public override int GetHashCode() => ID.GetHashCode();
    }
}
