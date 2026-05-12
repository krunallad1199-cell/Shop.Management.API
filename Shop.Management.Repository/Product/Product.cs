using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Product;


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

                var productExists = await _context.Products.Where(x => x.ProductName == _productDto.productName && x.IsDeleted != true).Select(x => x).FirstOrDefaultAsync();
                if (productExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Product Name already exists !!";
                    return res;
                }

                DBContext.Models.Product data = new()
                {
                    ProductName = _productDto.productName,
                    SubCategoryId = _productDto.subCategoryId,
                    SupplierId = _productDto.supplierId,
                    StockUnitCount = _productDto.stockUnitCount,
                    CostPrice = _productDto.costPrice,
                    SellingPrice = _productDto.sellingPrice,
                    StockQty = _productDto.stockQty,
                    ReorderLevel = _productDto.reorderLevel,
                    UnitTypeId = _productDto.unitTypeId,
                    IsActive = _productDto.isActive ?? true,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now,
                };

                _context.Products.Add(data);
                _context.SaveChanges();

                await LogActivity(username, "CREATE_PRODUCT", "Products", data.ProductId, $"Created product: {data.ProductName}", null);

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product Saved Successfully!";

                return res;
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? " Inner: " + ex.InnerException.Message : "";
                _logger.LogError(ex.Message + innerMsg + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message + innerMsg;
                return res;
            }
        }

        public override async Task<Response<List<ProductDto>>> GetAllActiveProducts()
        {
            try
            {
                List<DBContext.Models.Product> ProductList = await _context.Products.Where(x => x.IsDeleted == false).Select(cm => cm).ToListAsync();
                List<ProductDto> Productdata = ProductList.Select(item => new ProductDto()
                {
                    productId = item.ProductId,
                    productName = item.ProductName,
                    sellingPrice = item.SellingPrice,
                    stockQty = item.StockQty,
                    stockUnitCount = item.StockUnitCount,
                    subCategoryId = item.SubCategoryId,
                    supplierId = item.SupplierId,
                    costPrice = item.CostPrice,
                    isActive = item.IsActive,
                    isDeleted = item.IsDeleted,
                    reorderLevel = item.ReorderLevel,
                    unitTypeId = item.UnitTypeId,
                    createdDate = item.CreatedDate,
                    createdBy = item.CreatedBy,
                    updateDate = item.UpdateDate,
                    updateBy = item.UpdateBy,
                    deletedDate = item.DeletedDate,
                    deletedBy = item.DeletedBy,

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
                        sellingPrice = Products.SellingPrice,
                        stockQty = Products.StockQty,
                        stockUnitCount = Products.StockUnitCount,
                        subCategoryId = Products.SubCategoryId,
                        supplierId = Products.SupplierId,
                        costPrice = Products.CostPrice,
                        isActive = Products.IsActive,
                        isDeleted = Products.IsDeleted,
                        reorderLevel = Products.ReorderLevel,
                        unitTypeId = Products.UnitTypeId,
                        createdDate = Products.CreatedDate,
                        createdBy = Products.CreatedBy,
                        updateDate = Products.UpdateDate,
                        updateBy = Products.UpdateBy,
                        deletedDate = Products.DeletedDate,
                        deletedBy = Products.DeletedBy,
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
                    var productExists = await _context.Products.Where(x => x.ProductName == _productDto.productName && x.IsDeleted != true).Select(x => x).FirstOrDefaultAsync();
                    if (productExists != null && productExists.ProductId != CM.ProductId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Product Name already exists !!";
                        return res;
                    }

                    CM.ProductName = _productDto.productName;
                    CM.SubCategoryId = _productDto.subCategoryId;
                    CM.SupplierId = _productDto.supplierId;
                    CM.StockUnitCount = _productDto.stockUnitCount;
                    CM.CostPrice = _productDto.costPrice;
                    CM.SellingPrice = _productDto.sellingPrice;
                    CM.StockQty = _productDto.stockQty;
                    CM.ReorderLevel = _productDto.reorderLevel;
                    CM.UnitTypeId = _productDto.unitTypeId;
                    CM.IsActive = _productDto.isActive;
                    CM.UpdateBy = username;
                    CM.UpdateDate = DateTime.Now;
                    _context.SaveChanges();

                    await LogActivity(username, "UPDATE_PRODUCT", "Products", CM.ProductId, $"Updated product details for: {CM.ProductName}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product details Updated Successfully!";

                return res;
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? " Inner: " + ex.InnerException.Message : "";
                _logger.LogError(ex.Message + innerMsg + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message + innerMsg;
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
                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
                    _context.SaveChanges();

                    await LogActivity(username, "DELETE_PRODUCT", "Products", CM.ProductId, $"Deleted product: {CM.ProductName}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Product Deleted Successfully!";

                return res;
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? " Inner: " + ex.InnerException.Message : "";
                _logger.LogError(ex.Message + innerMsg + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message + innerMsg;
                return res;
            }
        }

        public override async Task<Response<string>> DeleteMultipleProducts(List<int> ids, string username)
        {
            Response<string> res = new();
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please select at least one product to delete.";
                    return res;
                }

                int successCount = 0;
                foreach (var id in ids)
                {
                    var product = await _context.Products.FindAsync(id);
                    if (product == null) continue;

                    product.IsDeleted = true;
                    product.DeletedBy = username;
                    product.DeletedDate = DateTime.Now;
                    successCount++;
                }

                if (successCount > 0)
                    await _context.SaveChangesAsync();

                res.isSuccess = true;
                res.code = "Success";
                res.message = $"Successfully deleted {successCount} product(s).";
                return res;
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? " Inner: " + ex.InnerException.Message : "";
                _logger.LogError(ex.Message + innerMsg + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message + innerMsg;
                return res;
            }
        }
    }
}
