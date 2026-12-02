using DTO_s;
using Entities;

namespace Services
{
    public interface IProductService
    {
       Task<IEnumerable<ProductDTOResponse>> GetProducts();
    }
}