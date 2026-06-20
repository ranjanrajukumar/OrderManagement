using Microsoft.EntityFrameworkCore;
using OrderManagement.Data;
using OrderManagement.Models;

namespace OrderManagement.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderHeader>> GetAllAsync()
        {
            return await _context.OrderHeaders.ToListAsync();
        }

        public async Task<OrderHeader> GetByIdAsync(int id)
        {
            return await _context.OrderHeaders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.OrderId == id);
        }

        public async Task AddAsync(OrderHeader order)
        {
            await _context.OrderHeaders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OrderHeader order)
        {
            _context.OrderHeaders.Update(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _context.OrderHeaders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.OrderId == id);

            if (order != null)
            {
                _context.OrderItems.RemoveRange(order.OrderItems);

                _context.OrderHeaders.Remove(order);

                await _context.SaveChangesAsync();
            }
        }
    }
}