using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace inventory.core.Models
{
    public class Category : IEquatable<Category>
    {
        [Key]
        public Guid ID { get; set; }
        public string? Name { get; set; }
        public Guid? CategoryID { get; set; }
        public bool Status { get; set; }

        [ForeignKey(nameof(CategoryID))]
        public virtual Category? ParentCategory { get; set; }

        // Collection navigation property pointing to child categories
        public virtual ICollection<Category> ChildCategories { get; set; } = new List<Category>();

        public override bool Equals(object? obj) => (obj is null || !(obj is Category)) ? false : Equals((Category)obj);
        public bool Equals(Category? other) =>(other is null)?false:ID.Equals(other.ID);
        public override int GetHashCode() => ID.GetHashCode();
    }
}
