using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ProductAttributeValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Repository.ProductAttributeValue
{
    public class ProductAttributeValueRepository<T> : IProductAttributeValueRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ProductAttributeValueRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }


        public virtual Task<Response<string>> SaveProductAttributeValue(ProductAttributeValueDto _productAttributeValueDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ProductAttributeValueDto>>> GetAllProductAttributeValue()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<ProductAttributeValueDto>> GetByIdProductAttributeValue(int Id)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateProductAttributeValue(ProductAttributeValueDto _productAttributeValueDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteProductAttributeValue(int Id, string username)
        {
            throw new NotImplementedException();
        }
    }
}
