using Entities;

namespace Repositories
{
    public interface IOrderRepository
    {
        Task<Order> GetOrderById(int id);
        Task<Order> PostOrder(Order order);
    }
}