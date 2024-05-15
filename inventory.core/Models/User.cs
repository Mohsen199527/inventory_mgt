using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class User
    {
        [Key]
        public Guid id { get; set; }
        public string? Name { get; set; }
        public string? Password { get; set; }
        public bool Status { get; set; }
    }
}
