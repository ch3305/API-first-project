using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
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