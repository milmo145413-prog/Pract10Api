using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly EntityApiContext _context;

        public OrderItemRepository(EntityApiContext context)
        {
            _context = context;
        }

        public async Task<List<OrderItem>> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            return await _context.OrderItems
                .OrderBy(i => i.ID_orderItems)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<int> CountAsync(CancellationToken ct)
            => await _context.OrderItems.CountAsync(ct);

        public async Task<OrderItem?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.OrderItems
                .FirstOrDefaultAsync(i => i.ID_orderItems == id, ct);
        }

        public async Task AddAsync(OrderItem orderItem)
            => await _context.OrderItems.AddAsync(orderItem);

        public void Update(OrderItem orderItem)
            => _context.OrderItems.Update(orderItem);

        public void Remove(OrderItem orderItem)
            => _context.OrderItems.Remove(orderItem);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}