using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Models
{
    public class PurchaseLine
    {
        [Key]
        public Guid ID { get; set; }
        public Guid PurchaseID { get; set; }
        public Guid ItemUnitID { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        [ForeignKey(nameof(ItemUnitID))]
        public virtual ItemUnit? ItemUnit { get; set; }
        [ForeignKey(nameof(PurchaseID))]
        public virtual Purchase? Purchase { get; set; }
    }
}
