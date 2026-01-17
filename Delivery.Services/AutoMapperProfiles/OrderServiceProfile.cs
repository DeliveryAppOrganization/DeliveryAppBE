using AutoMapper;
using Delivery.Model.DTO;
using Delivery.Model.Entities;

namespace Delivery.Services.AutoMapperProfiles
{
    public class OrderServiceProfile : Profile
    {
        public OrderServiceProfile()
        {
            CreateMap<Order, OrderDTO>();
            CreateMap<OrderDTO, Order>();
        }
    }
}
