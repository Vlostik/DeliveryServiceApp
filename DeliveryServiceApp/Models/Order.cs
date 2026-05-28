using System;

namespace DeliveryServiceApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = "";
        public int CourierId { get; set; }
        public string CourierName { get; set; } = "";
        public int StatusId { get; set; }
        public string StatusName { get; set; } = "";
        public string DeliveryAddress { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }
}