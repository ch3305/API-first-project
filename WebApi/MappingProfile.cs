using AutoMapper;
using DTO_s;
using Entities;

namespace WebApi
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDTOResponse>();
            CreateMap<Product, ProductDTOResponse>();    

            CreateMap<OrderItemDTOPost, OrderItem>();
            CreateMap<OrderDTORequest, Order>();
            CreateMap<OrderItem, OrderItemDTOResponse>(); 
            CreateMap<Order, OrderDTOResponse>();

            CreateMap<User, UserDTOResponse>();
            CreateMap<UserDTORequest, User>();
        }
    }
}