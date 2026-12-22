using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
    public class ProductRepository : IProductRepository
    {
        private readonly StoreDbContext _dbContext;

        public ProductRepository(StoreDbContext db)
        {
            _dbContext = db;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _dbContext.Products
                .Include(p => p.Category)
                .ToListAsync();
        }
    }
}