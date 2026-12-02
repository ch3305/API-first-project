
using AutoMapper;
using DTO_s;
using Repositories;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        ICategoryRepository categoryRepository;
        IMapper mapper;
        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            this.categoryRepository = categoryRepository;
            this.mapper = mapper;
        }
       
            public async Task<IEnumerable<CategoryDTOResponse>> GetCategories()
        { 
            var categories = await categoryRepository.GetCategories();

            return mapper.Map<IEnumerable<CategoryDTOResponse>>(categories);
        }
        

        public async Task<CategoryDTOResponse> GetCategoryById(int id)
        {
            var category = await categoryRepository.GetCategoryById(id);
            if (category == null)
                return null;
            return mapper.Map<CategoryDTOResponse>(category);
        }


    }
}
