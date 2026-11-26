using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Order, OrderDTO>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderItems));

            CreateMap<OrderItem, OrderItemDTO>();

            CreateMap<CreateOrderDTO, Order>()
                .ForMember(d => d.OrderItems, o => o.Ignore())
                .ForMember(d => d.History, o => o.Ignore())
                .ForMember(d => d.Order_date, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore());

            CreateMap<UpdateOrderDTO, Order>()
                .ForMember(d => d.OrderItems, o => o.Ignore())
                .ForMember(d => d.History, o => o.Ignore());

            CreateMap<Product, ProductDTO>();
            CreateMap<CreateProductDTO, Product>();
            CreateMap<UpdateProductDTO, Product>();

            CreateMap<Role, RoleDTO>();
            CreateMap<CreateRoleDTO, Role>();
            CreateMap<UpdateRoleDTO, Role>();

            CreateMap<User, UserDTO>();
            CreateMap<CreateUserDTO, User>();
            CreateMap<UpdateUserDTO, User>();

            CreateMap<Category, CategoryDTO>();
            CreateMap<CreateCategoryDTO, Category>();
            CreateMap<UpdateCategoryDTO, Category>();

            CreateMap<Cart, CartDTO>();
            CreateMap<CreateCartDTO, Cart>();
            CreateMap<UpdateCartDTO, Cart>();

            CreateMap<CartItem, CartItemDTO>();
            CreateMap<CreateCartItemDTO, CartItem>();
            CreateMap<UpdateCartItemDTO, CartItem>();

            CreateMap<OrderItem, OrderItemDTO>();
            CreateMap<CreateOrderItemDTO, OrderItem>();
            CreateMap<UpdateOrderItemDTO, OrderItem>();
        }
    }
}