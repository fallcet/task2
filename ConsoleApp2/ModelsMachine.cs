using System;

namespace ConsoleApp2.Models
{
    public class Machine
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public bool IsOnline { get; private set; } = false;
        public Guid? CurrentOrderId { get; private set; }

        public void SetOnline() => IsOnline = true;

        public void SetOffline()
        {
            IsOnline = false;
            CurrentOrderId = null;
        }

        public void AssignOrder(Guid orderId)
        {
            if (!IsOnline)
                throw new InvalidOperationException("Machine must be online to assign an order.");

            CurrentOrderId = orderId;
        }

        public void ClearAssignment() => CurrentOrderId = null;
    }
}
