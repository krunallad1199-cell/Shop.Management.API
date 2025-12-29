using Shop.Management.Entity.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Repository.Product
{
    public interface IProduct : IProductRepository<ProductDto>
    {
    }
}
