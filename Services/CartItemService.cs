using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly ICartItemRepository _repository;
        private readonly IMapper _mapper;

        public CartItemService(ICartItemRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<(List<CartItemDTO> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            var items = await _repository.GetAllAsync(page, pageSize, ct);
            var total = await _repository.CountAsync(ct);
            return (_mapper.Map<List<CartItemDTO>>(items), total);
        }

        public async Task<CartItemDTO?> GetByIdAsync(int id, CancellationToken ct)
        {
            var item = await _repository.GetByIdAsync(id, ct);
            return item is null ? null : _mapper.Map<CartItemDTO>(item);
        }

        public async Task<CartItemDTO> CreateAsync(CreateCartItemDTO dto, CancellationToken ct)
        {
            var item = _mapper.Map<CartItem>(dto);
            await _repository.AddAsync(item);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CartItemDTO>(item);
        }

        public async Task<CartItemDTO?> UpdateAsync(int id, UpdateCartItemDTO dto, CancellationToken ct)
        {
            var item = await _repository.GetByIdAsync(id, ct);
            if (item is null) return null;

            _mapper.Map(dto, item);
            _repository.Update(item);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CartItemDTO>(item);
        }

        public async Task<CartItemDTO?> PatchAsync(int id, PatchCartItemDTO dto, CancellationToken ct)
        {
            var item = await _repository.GetByIdAsync(id, ct);
            if (item is null) return null;

            if (dto.Cart_ID is not null) item.Cart_ID = dto.Cart_ID.Value;
            if (dto.Product_ID is not null) item.Product_ID = dto.Product_ID.Value;
            if (dto.Quantity is not null) item.Quantity = dto.Quantity.Value;

            _repository.Update(item);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CartItemDTO>(item);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var item = await _repository.GetByIdAsync(id, ct);
            if (item is null) return false;

            _repository.Remove(item);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}