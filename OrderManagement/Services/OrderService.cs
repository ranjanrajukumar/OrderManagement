using OrderManagement.Models;
using OrderManagement.Repositories;

namespace OrderManagement.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<OrderHeader>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<OrderHeader> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(OrderHeader order)
        {
            order.TotalAmount = order.OrderItems.Sum(x =>
            {
                x.Amount = x.Quantity * x.Rate;
                return x.Amount;
            });

            await _repository.AddAsync(order);
        }

        public async Task UpdateAsync(OrderHeader order)
        {
            order.TotalAmount = order.OrderItems.Sum(x =>
            {
                x.Amount = x.Quantity * x.Rate;
                return x.Amount;
            });

            await _repository.UpdateAsync(order);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}