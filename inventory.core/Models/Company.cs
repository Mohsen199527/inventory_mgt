using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class Company:IEquatable<Company>
    {
        [Key]
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public override bool Equals(object? obj) => (obj is null || !(obj is Company)) ? false : Equals((Company)obj);
        public bool Equals(Company? other) => other is null ? false : ID.Equals(other.ID);
        public override int GetHashCode() => ID.GetHashCode();
    }
}
