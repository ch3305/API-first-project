using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderRepository:IOrderRepository
    {
        StoreDbContext storeDb;
        public OrderRepository(StoreDbContext db)
        {
            storeDb = db;
        }
        public async Task<Order> GetOrderById(int id)
        {
            var order = await storeDb.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if(order == null)
                return null;
            return order;
        }
        public async Task<Order> PostOrder(Order order)
        {
            storeDb.Orders.Add(order);
            await storeDb.SaveChangesAsync();
            return order;
        }
    }
}
