using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly EntityApiContext _context;

        public CartItemRepository(EntityApiContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            return await _context.CartItems
                .OrderBy(c => c.ID_cartItems)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<int> CountAsync(CancellationToken ct)
            => await _context.CartItems.CountAsync(ct);

        public async Task<CartItem?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(c => c.ID_cartItems == id, ct);
        }

        public async Task AddAsync(CartItem cartItem)
            => await _context.CartItems.AddAsync(cartItem);

        public void Update(CartItem cartItem)
            => _context.CartItems.Update(cartItem);

        public void Remove(CartItem cartItem)
            => _context.CartItems.Remove(cartItem);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}