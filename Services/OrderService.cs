using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<(List<OrderDTO> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            var items = await _repository.GetAllAsync(page, pageSize, ct);
            var total = await _repository.CountAsync(ct);
            return (_mapper.Map<List<OrderDTO>>(items), total);
        }

        public async Task<OrderDTO?> GetByIdAsync(int id, CancellationToken ct)
        {
            var order = await _repository.GetByIdAsync(id, ct);
            return order is null ? null : _mapper.Map<OrderDTO>(order);
        }

        public async Task<OrderDTO> CreateAsync(CreateOrderDTO dto, CancellationToken ct)
        {
            var order = _mapper.Map<Order>(dto);
            order.Order_date = DateTime.UtcNow;
            order.Status = "Created";
            await _repository.AddAsync(order);
            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task<OrderDTO?> UpdateAsync(int id, UpdateOrderDTO dto, CancellationToken ct)
        {
            var order = await _repository.GetByIdAsync(id, ct);
            if (order is null) return null;

            _mapper.Map(dto, order);
            _repository.Update(order);
            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task<OrderDTO?> PatchAsync(int id, PatchOrderDTO dto, CancellationToken ct)
        {
            var order = await _repository.GetByIdAsync(id, ct);
            if (order is null) return null;

            if (dto.Order_number is not null) order.Order_number = dto.Order_number;
            if (dto.Order_date is not null) order.Order_date = dto.Order_date;
            if (dto.Total_amount is not null) order.Total_amount = dto.Total_amount.Value;
            if (dto.Shipping_address is not null) order.Shipping_address = dto.Shipping_address;
            if (dto.Contact_phone is not null) order.Contact_phone = dto.Contact_phone;
            if (dto.Payment_method is not null) order.Payment_method = dto.Payment_method;

            _repository.Update(order);
            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var order = await _repository.GetByIdAsync(id, ct);
            if (order is null) return false;

            _repository.Remove(order);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<OrderDTO> PlaceOrderAsync(int orderId, CancellationToken ct)
        {
            var order = await _repository.GetByIdAsync(orderId, ct)
                ?? throw new KeyNotFoundException($"Заказ {orderId} не найден");

            if (order.Status == "Placed")
                throw new InvalidOperationException("Заказ уже оформлен");

            if (!order.OrderItems.Any())
                throw new InvalidOperationException("Нет позиций для оформления заказа");

            var productIds = order.OrderItems.Select(i => i.Product_id).Distinct().ToList();
            var products = await _repository.GetProductsByIdsAsync(productIds, ct);

            foreach (var item in order.OrderItems)
            {
                var product = products.FirstOrDefault(p => p.ID_products == item.Product_id)
                    ?? throw new InvalidOperationException($"Товар {item.Product_id} не найден");

                if (product.Stock_quantity < item.Quantity)
                    throw new InvalidOperationException(
                        $"Недостаточно товара «{product.Title}»: запрошено {item.Quantity}, доступно {product.Stock_quantity}");

                product.Stock_quantity -= item.Quantity;
            }

            order.Status = "Placed";

            await _repository.AddHistoryAsync(new OrderHistory
            {
                OrderId = orderId,
                ActionType = "Placed",
                CreatedAt = DateTime.UtcNow
            });

            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task<OrderDTO> CancelOrderAsync(int orderId, CancellationToken ct)
        {
            var order = await _repository.GetByIdAsync(orderId, ct)
                ?? throw new KeyNotFoundException($"Заказ {orderId} не найден");

            if (!await _repository.HasActivePlacementAsync(orderId, ct))
                throw new KeyNotFoundException("Нет активной записи об оформлении заказа для отмены");

            var productIds = order.OrderItems.Select(i => i.Product_id).Distinct().ToList();
            var products = await _repository.GetProductsByIdsAsync(productIds, ct);

            foreach (var item in order.OrderItems)
            {
                var product = products.FirstOrDefault(p => p.ID_products == item.Product_id);
                if (product is not null)
                    product.Stock_quantity += item.Quantity;
            }

            order.Status = "Cancelled";

            await _repository.AddHistoryAsync(new OrderHistory
            {
                OrderId = orderId,
                ActionType = "Cancelled",
                CreatedAt = DateTime.UtcNow
            });

            await _repository.SaveChangesAsync();
            return _mapper.Map<OrderDTO>(order);
        }
    }
}