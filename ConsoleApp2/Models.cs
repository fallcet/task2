using System;

namespace ConsoleApp2.Models
{
    public enum ProductionOrderStatus
    {
        Created,
        InProgress,
        Completed,
        Cancelled
    }

    public class ProductionOrder
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string OrderNumber { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public ProductionOrderStatus Status { get; set; } = ProductionOrderStatus.Created;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public bool Validate(out string? error)
        {
            if (string.IsNullOrWhiteSpace(OrderNumber))
            {
                error = "OrderNumber is required.";
                return false;
            }

            if (Quantity <= 0)
            {
                error = "Quantity must be greater than zero.";
                return false;
            }

            error = null;
            return true;
        }

        public void Start()
        {
            if (Status != ProductionOrderStatus.Created) return;
            Status = ProductionOrderStatus.InProgress;
            StartedAt = DateTime.UtcNow;
        }

        public void Complete()
        {
            if (Status != ProductionOrderStatus.InProgress) return;
            Status = ProductionOrderStatus.Completed;
            CompletedAt = DateTime.UtcNow;
        }
    }
}