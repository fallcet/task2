using System;

namespace ConsoleApp2.Models
{
    public class ProductionEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? ProductionOrderId { get; set; }
        public Guid? MachineId { get; set; }
        public ProductionEventType EventType { get; set; }
        public string Details { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
