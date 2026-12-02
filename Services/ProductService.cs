using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using DTO_s;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Services
{
    public class ProductService : IProductService
    {
        IProductRepository productRepository;
        IMapper mapper;
        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            this.productRepository = productRepository;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<ProductDTOResponse>> GetProducts()
        {
            var products = await productRepository.GetProducts();
            return products.Select(p => mapper.Map<ProductDTOResponse>(p));
        }
    }
}
