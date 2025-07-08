using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    [Table("OutboundOrders")]
    public class OutboundOrder
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }
        public string Code { get; set; }
        public TransferStatus Status { get; set; }
        public double TotalAmount { get; set; }
        public string ShippingAddress { get; set; }
        public DateTime? ShippedDate { get; set; }
        public string Note { get; set; } 
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<OutboundOrderItem> OutboundOrderItems { get; set; }
    }
}
