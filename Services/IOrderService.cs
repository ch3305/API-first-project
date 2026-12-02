using DTO_s;
using Entities;

namespace Services
{
    public interface IOrderService
    {
       Task<OrderDTOResponse> PostOrder(Order order);
       Task<OrderDTOResponse> GetOrderById(int id);
    }
}