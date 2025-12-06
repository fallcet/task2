using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsoleApp2.Models;

namespace ConsoleApp2.Repositories
{
    public class InMemoryProductionOrderRepository : IProductionOrderRepository
    {
        private readonly List<ProductionOrder> _orders = new();

        public Task AddAsync(ProductionOrder order)
        {
            _orders.Add(order);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<ProductionOrder>> GetAllAsync()
        {
            return Task.FromResult(_orders.AsEnumerable());
        }

        public Task<ProductionOrder?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(_orders.FirstOrDefault(o => o.Id == id));
        }

        public Task UpdateAsync(ProductionOrder order)
        {
            
            return Task.CompletedTask;
        }
    }
}
