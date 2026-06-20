using OrderManagement.Models;

namespace OrderManagement.Repositories
{
    public interface IOrderRepository
    {
        Task<List<OrderHeader>> GetAllAsync();
        Task<OrderHeader> GetByIdAsync(int id);
        Task AddAsync(OrderHeader order);
        Task UpdateAsync(OrderHeader order);
        Task DeleteAsync(int id);
    }
}