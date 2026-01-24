using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Category;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Repository.Product
{
    public class Product : ProductRepository<ProductDto>, IProduct
    {
        private readonly ILogger _logger;
        public Product(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }


        public override async Task<Response<string>> SaveProduct(ProductDto _productDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_productDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Product details";
                    return res;
                }

                var productExists = await _context.Products.Where(x => x.ProductName == _productDto.productName).Select(x => x).FirstOrDefaultAsync();
                if (productExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = " Product already exists !!";
                    return res;
                }

                DBContext.Models.Product data = new()
                {
                    ProductName = _productDto.productName,
                };

                _context.Products.Add(data);
                _context.SaveChanges();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product Saved Successfully!";

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }

        public override async Task<Response<List<ProductDto>>> GetAllActiveProducts()
        {
            try
            {
                List<DBContext.Models.Product> ProductList = await _context.Products.Select(cm => cm).ToListAsync();
                List<ProductDto> Productdata = ProductList.Select(item => new ProductDto()
                {
                    productId = item.ProductId,
                    productName = item.ProductName,
                    //description = item.de,
                }).ToList();

                if (Productdata.Count > 0)
                    return new Response<List<ProductDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = Productdata
                    };

                return new Response<List<ProductDto>> { isSuccess = false, code = "Error", message = "Product Data Not Available !!" };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<ProductDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<ProductDto>> GetProductById(int Id)
        {
            try
            {
                DBContext.Models.Product? Products = await _context.Products.Where(x => x.ProductId == Id).Select(x => x).FirstOrDefaultAsync();

                if (Products != null)
                {
                    ProductDto CD = new()
                    {
                        productId = Products.ProductId,
                        productName = Products.ProductName,
                    };
                    return new Response<ProductDto> { isSuccess = true, code = "Success", data = CD };
                }

                return new Response<ProductDto> { isSuccess = false, code = "Error", message = "Please Enter Valid Product ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<ProductDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateProduct(ProductDto _productDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_productDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Product details";
                    return res;
                }

                DBContext.Models.Product? CM = await _context.Products.Where(x => x.ProductId == _productDto.productId).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Product ID";
                }
                else
                {
                    var productExists = await _context.Products.Where(x => x.ProductName == _productDto.productName).Select(x => x).FirstOrDefaultAsync();
                    if (productExists != null && productExists.ProductId != CM.ProductId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = " Product already exists !!";
                        return res;
                    }

                    CM.ProductName = _productDto.productName;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product details Updated Successfully!";

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }

        public override async Task<Response<string>> DeleteProduct(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Product ID";
                    return res;
                }

                DBContext.Models.Product? CM = await _context.Products.Where(x => x.ProductId == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This Product Is Not Available";
                    return res;
                }
                else
                {
                    _context.Products.Remove(CM);
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product Deleted Successfully!";

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }
    }
}
