using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<(List<ProductDTO> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            var items = await _repository.GetAllAsync(page, pageSize, ct);
            var total = await _repository.CountAsync(ct);
            return (_mapper.Map<List<ProductDTO>>(items), total);
        }

        public async Task<ProductDTO?> GetByIdAsync(int id, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(id, ct);
            return product is null ? null : _mapper.Map<ProductDTO>(product);
        }

        public async Task<ProductDTO> CreateAsync(CreateProductDTO dto, CancellationToken ct)
        {
            var product = _mapper.Map<Product>(dto);
            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
            return _mapper.Map<ProductDTO>(product);
        }

        public async Task<ProductDTO?> UpdateAsync(int id, UpdateProductDTO dto, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(id, ct);
            if (product is null) return null;

            _mapper.Map(dto, product);
            _repository.Update(product);
            await _repository.SaveChangesAsync();
            return _mapper.Map<ProductDTO>(product);
        }

        public async Task<ProductDTO?> PatchAsync(int id, PatchProductDTO dto, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(id, ct);
            if (product is null) return null;

            if (dto.Title is not null) product.Title = dto.Title;
            if (dto.Discription is not null) product.Discription = dto.Discription;
            if (dto.Price is not null) product.Price = dto.Price.Value;
            if (dto.ID_category is not null) product.ID_category = dto.ID_category.Value;
            if (dto.Stock_quantity is not null) product.Stock_quantity = dto.Stock_quantity.Value;

            _repository.Update(product);
            await _repository.SaveChangesAsync();
            return _mapper.Map<ProductDTO>(product);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(id, ct);
            if (product is null) return false;

            _repository.Remove(product);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}