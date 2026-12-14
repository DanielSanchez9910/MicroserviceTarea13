using AutoMapper;
using BusinessLogicLayer.DTOs;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Mappers;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        // Los totales y el identificador los calcula el servicio, no el cliente.
        CreateMap<OrderItemAddRequest, OrderItem>()
            .ForMember(d => d.TotalPrice, o => o.Ignore());
        CreateMap<OrderItemUpdateRequest, OrderItem>()
            .ForMember(d => d.TotalPrice, o => o.Ignore());
        CreateMap<OrderAddRequest, Order>()
            .ForMember(d => d.OrderID, o => o.Ignore())
            .ForMember(d => d.TotalBill, o => o.Ignore());
        CreateMap<OrderUpdateRequest, Order>()
            .ForMember(d => d.TotalBill, o => o.Ignore());

        // El nombre y la categoría no se guardan en el pedido: vienen del producto.
        CreateMap<OrderItem, OrderItemResponse>()
            .ForMember(d => d.ProductName, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore());

        // Solo copia nombre y categoría. El precio y la cantidad son los del pedido.
        CreateMap<ProductDTO, OrderItemResponse>()
            .ForMember(d => d.ProductID, o => o.Ignore())
            .ForMember(d => d.UnitPrice, o => o.Ignore())
            .ForMember(d => d.Quantity, o => o.Ignore())
            .ForMember(d => d.TotalPrice, o => o.Ignore());
        // El nombre y el correo no se guardan en el pedido: vienen del usuario.
        CreateMap<Order, OrderResponse>()
            .ForMember(d => d.UserPersonName, o => o.Ignore())
            .ForMember(d => d.Email, o => o.Ignore());

        CreateMap<UserDTO, OrderResponse>()
            .ForMember(d => d.UserPersonName, o => o.MapFrom(s => s.PersonName))
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.OrderID, o => o.Ignore())
            .ForMember(d => d.OrderDate, o => o.Ignore())
            .ForMember(d => d.TotalBill, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore());
    }
}
