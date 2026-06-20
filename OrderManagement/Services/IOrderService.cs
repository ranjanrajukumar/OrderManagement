using OrderManagement.Models;

namespace OrderManagement.Services
{
    public interface IOrderService
    {
        Task<List<OrderHeader>> GetAllAsync();
        Task<OrderHeader> GetByIdAsync(int id);
        Task AddAsync(OrderHeader order);
        Task UpdateAsync(OrderHeader order);
        Task DeleteAsync(int id);
    }
}