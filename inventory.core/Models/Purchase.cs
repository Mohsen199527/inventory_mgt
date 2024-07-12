using System.ComponentModel.DataAnnotations;
namespace inventory.core.Models
{
    public class Purchase
    {
        [Key]
        public Guid ID { get; set; }
        public string? Code { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal Total { get; set; }
        public Guid SupplierID { get; set; }
        public bool PostPaid { get; set; }
        public string? Details { get; set; }
        public ICollection<PurchaseLine>? PurchaseLines { get; set; }
    }
}
