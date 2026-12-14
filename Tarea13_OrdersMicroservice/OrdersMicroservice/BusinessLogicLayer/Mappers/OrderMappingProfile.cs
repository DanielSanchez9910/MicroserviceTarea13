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

        CreateMap<OrderItem, OrderItemResponse>();
        CreateMap<Order, OrderResponse>();
    }
}
