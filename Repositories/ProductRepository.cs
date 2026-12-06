using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
    public class ProductRepository : IProductRepository
    {
        StoreDbContext _dbContent;
        public ProductRepository(StoreDbContext db)
        {
            _dbContent = db;
        }
        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _dbContent.Products.ToListAsync();
        }
    }
}
