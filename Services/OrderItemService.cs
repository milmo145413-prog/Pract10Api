using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _repository;
        private readonly IMapper _mapper;

        public OrderItemService(IOrderItemRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<(List<OrderItemDTO> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            var items = await _repository.GetAllAsync(page, pageSize, ct);
            var total = await _repository.CountAsync(ct);
            return (_mapper.Map<List<OrderItemDTO>>(items), total);
        }

        public async Task<OrderItemDTO?> GetByIdAsync(int id, CancellationToken ct)
        {
            var item = await _repository.GetByIdAsync(id, ct);
            return item is null ? null : _mapper.Map<OrderItemDTO>(item);
        }

        public async Task<OrderItemDTO> CreateAsync(CreateOrderItemDTO dto, CancellationToken ct)
        {
            var item = _mapper.Map<OrderItem>(dto);
            await _repository.AddAsync(item);
            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderItemDTO>(item);
        }

        public async Task<OrderItemDTO?> UpdateAsync(int id, UpdateOrderItemDTO dto, CancellationToken ct)
        {
            var item = await _repository.GetByIdAsync(id, ct);
            if (item is null) return null;

            _mapper.Map(dto, item);
            _repository.Update(item);
            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderItemDTO>(item);
        }

        public async Task<OrderItemDTO?> PatchAsync(int id, PatchOrderItemDTO dto, CancellationToken ct)
        {
            var item = await _repository.GetByIdAsync(id, ct);
            if (item is null) return null;

            if (dto.Order_id is not null) item.Order_id = dto.Order_id.Value;
            if (dto.Product_id is not null) item.Product_id = dto.Product_id.Value;
            if (dto.Quantity is not null) item.Quantity = dto.Quantity.Value;
            if (dto.Price_per_unit is not null) item.Price_per_unit = dto.Price_per_unit.Value;
            if (dto.Total_price is not null) item.Total_price = dto.Total_price.Value;

            _repository.Update(item);
            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderItemDTO>(item);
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