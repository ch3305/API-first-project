using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly StoreDbContext storeDb;

        public OrderRepository(StoreDbContext db)
        {
            storeDb = db;
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await storeDb.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        
        public async Task<Order> PostOrder(Order order)
        {
            var productIds = order.OrderItems.Select(i => i.ProductId).Distinct().ToList();

            var prices = await storeDb.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.Price);

            if (productIds.Any(id => !prices.ContainsKey(id)))
                return null;

         
            order.OrderSum = order.OrderItems.Sum(i => prices[i.ProductId] * i.Quantity);
            order.Date = DateOnly.FromDateTime(DateTime.Now);

            storeDb.Orders.Add(order);
            await storeDb.SaveChangesAsync();
             return await GetOrderById(order.Id);
        }
    }
}