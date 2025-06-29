using System;
using System.Collections.Generic;
using wm_be.DTOs.Customers;
using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.OutboundOrder
{
    public class OutboundOrderDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public CustomerDto Customer { get; set; }
        public string Code { get; set; }
        public string ShippingAddress { get; set; }
        public double TotalAmount { get; set; }
        public DateTime? ShippedDate { get; set; }
        public string Note { get; set; }
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public TransferStatus Status { get; set; }
    }
}
