using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly EntityApiContext _context;

        public ProductRepository(EntityApiContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            return await _context.Products
                .OrderBy(p => p.ID_products)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<int> CountAsync(CancellationToken ct)
            => await _context.Products.CountAsync(ct);

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.ID_products == id, ct);
        }

        public async Task AddAsync(Product product)
            => await _context.Products.AddAsync(product);

        public void Update(Product product)
            => _context.Products.Update(product);

        public void Remove(Product product)
            => _context.Products.Remove(product);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}