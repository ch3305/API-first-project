using DTO_s;
using Entities;

namespace Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDTOResponse>> GetCategories();
        Task<CategoryDTOResponse> GetCategoryById(int id);
    }
}