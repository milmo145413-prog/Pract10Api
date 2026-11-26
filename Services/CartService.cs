using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;
        private readonly IMapper _mapper;

        public CartService(ICartRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<(List<CartDTO> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            var items = await _repository.GetAllAsync(page, pageSize, ct);
            var total = await _repository.CountAsync(ct);
            return (_mapper.Map<List<CartDTO>>(items), total);
        }

        public async Task<CartDTO?> GetByIdAsync(int id, CancellationToken ct)
        {
            var cart = await _repository.GetByIdAsync(id, ct);
            return cart is null ? null : _mapper.Map<CartDTO>(cart);
        }

        public async Task<CartDTO> CreateAsync(CreateCartDTO dto, CancellationToken ct)
        {
            var cart = _mapper.Map<Cart>(dto);
            await _repository.AddAsync(cart);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CartDTO>(cart);
        }

        public async Task<CartDTO?> UpdateAsync(int id, UpdateCartDTO dto, CancellationToken ct)
        {
            var cart = await _repository.GetByIdAsync(id, ct);
            if (cart is null) return null;

            _mapper.Map(dto, cart);
            _repository.Update(cart);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CartDTO>(cart);
        }

        public async Task<CartDTO?> PatchAsync(int id, PatchCartDTO dto, CancellationToken ct)
        {
            var cart = await _repository.GetByIdAsync(id, ct);
            if (cart is null) return null;

            if (dto.ID_user is not null) cart.ID_user = dto.ID_user.Value;

            _repository.Update(cart);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CartDTO>(cart);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var cart = await _repository.GetByIdAsync(id, ct);
            if (cart is null) return false;

            _repository.Remove(cart);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}