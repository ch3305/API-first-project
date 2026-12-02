using AutoMapper;
using DTO_s;
using Entities;

namespace WebApi
{
    public class AutoMapper:Profile
    {
        public AutoMapper()
        {
            CreateMap<Category, CategoryDTOResponse>();
            CreateMap<Order, OrderDTOReqeust>().ReverseMap();
            CreateMap<Order, OrderDTOResponse>();
            CreateMap<OrderItem, OrderItemDTORequest>().ReverseMap();
            CreateMap<OrderItem, OrderItemDTOResponse>();
            CreateMap<Product, ProductDTOResponse>();
            CreateMap<User, UserDTOPRespone>().ReverseMap();
            CreateMap<UserDTORequest , User>().ReverseMap();
        }
    }
}
