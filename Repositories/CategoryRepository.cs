using System;
using System.Collections.Generic;
using System.Text;
using DTO_s;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        StoreDbContext dbContext;
        public CategoryRepository(StoreDbContext db)
        {
            dbContext = db;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await dbContext.Categories.ToListAsync();
        public async Task<Category> GetCategoryById(int id)
        {
            var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
                return null;
            return category;
        }
       
    }
}
