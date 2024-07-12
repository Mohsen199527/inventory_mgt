using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class Role
    {
        [Key]
        public Guid id { get; set; }
        public Guid UserId { get; set; }
        public string? RoleName { get; set; }
    }

}
