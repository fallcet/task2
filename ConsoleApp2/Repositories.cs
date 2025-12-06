using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ConsoleApp2.Models;

namespace ConsoleApp2.Repositories
{
    public interface IProductionOrderRepository
    {
        Task<IEnumerable<ProductionOrder>> GetAllAsync();
        Task<ProductionOrder?> GetByIdAsync(Guid id);
        Task AddAsync(ProductionOrder order);
        Task UpdateAsync(ProductionOrder order);
    }
}

