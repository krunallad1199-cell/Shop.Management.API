using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ProductAttributeValue;


namespace Shop.Management.Repository.ProductAttributeValue
{
    public class ProductAttributeValue : ProductAttributeValueRepository<ProductAttributeValueDto>, IProductAttributeValue
    {
        private readonly ILogger _logger;
        public ProductAttributeValue(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }

        public override async Task<Response<string>> SaveProductAttributeValue(ProductAttributeValueDto _productAttributeValueDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_productAttributeValueDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter ProductAttributeValue details";
                    return res;
                }

                var ProductAttributeValueExists = await _context.ProductAttributeValues.Where(x => x.Id == _productAttributeValueDto.id).Select(x => x).FirstOrDefaultAsync();
                if (ProductAttributeValueExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Product Attribute  already exists !!";
                    return res;
                }

                DBContext.Models.ProductAttributeValue data = new()
                {
                    Id = _productAttributeValueDto.id,
                };

                _context.ProductAttributeValues.Add(data);
                _context.SaveChanges();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product Attribute  Saved Successfully!";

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

        public override async Task<Response<List<ProductAttributeValueDto>>> GetAllProductAttributeValue()
        {
            try
            {
                List<DBContext.Models.ProductAttributeValue> List = await _context.ProductAttributeValues.Select(cm => cm).ToListAsync();
                List<ProductAttributeValueDto> data = List.Select(item => new ProductAttributeValueDto()
                {
                    id = item.Id,
                    attributeId = item.AttributeId,
                    productId = item.ProductId,
                    valueBool= item.ValueBool,
                    valueString= item.ValueString,
                    valueDate= item.ValueDate,
                    valueNumber= item.ValueNumber,
                }).ToList();

                if (data.Count > 0)
                    return new Response<List<ProductAttributeValueDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = data
                    };

                return new Response<List<ProductAttributeValueDto>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<ProductAttributeValueDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<ProductAttributeValueDto>> GetByIdProductAttributeValue(int Id)
        {
            try
            {
                DBContext.Models.ProductAttributeValue? productAttributeValue = await _context.ProductAttributeValues.Where(x => x.Id == Id).Select(x => x).FirstOrDefaultAsync();

                if (productAttributeValue != null)
                {
                    ProductAttributeValueDto CD = new()
                    {
                        id = productAttributeValue.Id,
                        attributeId = productAttributeValue.AttributeId,
                        productId = productAttributeValue.ProductId,
                        valueBool = productAttributeValue.ValueBool,
                        valueString = productAttributeValue.ValueString,
                        valueDate = productAttributeValue.ValueDate,
                        valueNumber = productAttributeValue.ValueNumber,
                    };
                    return new Response<ProductAttributeValueDto> { isSuccess = true, code = "Success", data = CD };
                }

                return new Response<ProductAttributeValueDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<ProductAttributeValueDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateProductAttributeValue(ProductAttributeValueDto _productAttributeValueDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_productAttributeValueDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Product Attribute  details";
                    return res;
                }

                DBContext.Models.ProductAttributeValue? CM = await _context.ProductAttributeValues.Where(x => x.Id == _productAttributeValueDto.id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Product Attribute  ID";
                }
                else
                {
                    var ProductAttributeValueExists = await _context.ProductAttributeValues.Where(x => x.Id == _productAttributeValueDto.id).Select(x => x).FirstOrDefaultAsync();
                    if (ProductAttributeValueExists != null && ProductAttributeValueExists.Id != CM.Id)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Product Attribute already exists !!";
                        return res;
                    }

                    CM.Id = _productAttributeValueDto.id;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product Attribute  Updated Successfully!";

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

        public override async Task<Response<string>> DeleteProductAttributeValue(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Product Attribute  ID";
                    return res;
                }

                DBContext.Models.ProductAttributeValue? CM = await _context.ProductAttributeValues.Where(x => x.Id == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This Product Attribute  Not Available";
                    return res;
                }
                else
                {
                    _context.ProductAttributeValues.Remove(CM);
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product Attribute  Deleted Successfully!";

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
