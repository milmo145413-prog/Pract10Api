using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly EntityApiContext _context;

        public OrderRepository(EntityApiContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .OrderBy(o => o.ID_orders)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<int> CountAsync(CancellationToken ct)
            => await _context.Orders.CountAsync(ct);

        public async Task<Order?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.History)
                .FirstOrDefaultAsync(o => o.ID_orders == id, ct);
        }

        public async Task AddAsync(Order order) => await _context.Orders.AddAsync(order);

        public void Update(Order order) => _context.Orders.Update(order);

        public void Remove(Order order) => _context.Orders.Remove(order);

        public async Task<List<Product>> GetProductsByIdsAsync(List<int> ids, CancellationToken ct)
        {
            return await _context.Products
                .Where(p => ids.Contains(p.ID_products))
                .ToListAsync(ct);
        }

        public async Task AddHistoryAsync(OrderHistory history)
            => await _context.OrderHistories.AddAsync(history);

        public async Task<bool> HasActivePlacementAsync(int orderId, CancellationToken ct)
        {
            var placed = await _context.OrderHistories
                .AnyAsync(h => h.OrderId == orderId && h.ActionType == "Placed", ct);
            var cancelled = await _context.OrderHistories
                .AnyAsync(h => h.OrderId == orderId && h.ActionType == "Cancelled", ct);
            return placed && !cancelled;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}