using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class Store:IEquatable<Store>
    {
        [Key]
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool HasTelegram { get; set; }
        public bool HasWhatsapp { get; set; }
        public bool HasViber { get; set; }
        public bool IsUsed { get; set; }
        public bool Status { get; set; }
        public override bool Equals(object? obj) => (obj is null || !(obj is Store)) ? false : Equals((Store)obj);
        public bool Equals(Store? other) => (other is null) ? false : ID.Equals(other.ID);
        public override int GetHashCode() => ID.GetHashCode();
    }
}
