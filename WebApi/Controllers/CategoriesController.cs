using DTO_s;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTOResponse>>> Get()
        {
            var categories = await _categoryService.GetCategories();
            return Ok(categories);
        }

        // GET api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDTOResponse>> GetCategoryById(int id)
        {
            var category = await _categoryService.GetCategoryById(id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }
    }
}