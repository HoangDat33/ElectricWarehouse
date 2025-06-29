namespace wm_be.DTOs.InboundOrder
{
    public class InboundOrderDto
    {
        public Guid Id { get; set; }
        public Guid SupplierId { get; set; }
        public string Code { get; set; }
        public double TotalAmount { get; set; }
        public DateTime ExpectedDate { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string Note { get; set; }
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
