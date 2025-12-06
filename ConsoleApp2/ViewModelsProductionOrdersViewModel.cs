using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using ConsoleApp2.Models;
using ConsoleApp2.Repositories;

namespace ConsoleApp2.ViewModels
{
    public class ProductionOrdersViewModel : ViewModelBase
    {
        private readonly IProductionOrderRepository _repository;

        public ObservableCollection<ProductionOrder> Orders { get; } = new();

        private ProductionOrder? _selectedOrder;
        public ProductionOrder? SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged();
            }
        }

        public ProductionOrdersViewModel(IProductionOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task LoadAsync()
        {
            Orders.Clear();
            var list = await _repository.GetAllAsync();
            foreach (var o in list) Orders.Add(o);
        }

        public async Task<(bool Success, string? Error)> CreateOrderAsync(ProductionOrder order)
        {
            if (!order.Validate(out var error))
                return (false, error);

            await _repository.AddAsync(order);
            Orders.Add(order);
            return (true, null);
        }

        public async Task StartOrderAsync(ProductionOrder order)
        {
            order.Start();
            await _repository.UpdateAsync(order);
            OnPropertyChanged(nameof(Orders));
        }

        public async Task CompleteOrderAsync(ProductionOrder order)
        {
            order.Complete();
            await _repository.UpdateAsync(order);
            OnPropertyChanged(nameof(Orders));
        }
    }
}
