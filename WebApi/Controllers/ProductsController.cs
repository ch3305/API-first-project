using DTO_s;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTOResponse>>> Get()
        {
            var products = await _productService.GetProducts();
            return Ok(products);
        }
    }
}