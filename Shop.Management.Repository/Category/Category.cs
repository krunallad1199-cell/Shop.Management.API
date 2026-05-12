using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Category;

namespace Shop.Management.Repository.Category
{
    public class Category : CategoryRepository<CategoryDto>, ICategory
    {
        private readonly ILogger _logger;
        public Category(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }


        public override async Task<Response<string>> SaveCategory(CategoryDto _categoryDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_categoryDto == null || string.IsNullOrWhiteSpace(_categoryDto.CategoryName))
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Categoreis details";
                    return res;
                }

                var categoreisExists = await _context.Categories.Where(x => x.CategoryName == _categoryDto.CategoryName && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                if (categoreisExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Category Name already exists !!";
                    return res;
                }

                DBContext.Models.Category categorydata = new()
                {
                    CategoryName = _categoryDto.CategoryName ?? string.Empty,
                    ShopTypeId = _categoryDto.ShopTypeId,
                    SortOrder = _categoryDto.SortOrder,
                    ParentId = _categoryDto.ParentId,
                    IsActive = _categoryDto.IsActive ?? true,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now,
                };

                _context.Categories.Add(categorydata);
                _context.SaveChanges();

                await LogActivity(username, "CREATE_CATEGORY", "Categories", categorydata.CategoryId, $"Created category: {categorydata.CategoryName}", null);

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Category Saved Successfully!";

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

        public override async Task<Response<List<CategoryDto>>> GetAllActiveCategories()
        {
            try
            {
                List<DBContext.Models.Category> List = await _context.Categories.Where(x => x.IsDeleted == false).Select(cm => cm).ToListAsync();
                List<CategoryDto> data = List.Select(item => new CategoryDto()
                {
                    CategoryId = item.CategoryId,
                    CategoryName = item.CategoryName,
                    ShopTypeId = item.ShopTypeId,
                    SortOrder = item.SortOrder,
                    ParentId = item.ParentId,
                    IsActive = item.IsActive,
                    IsDeleted = item.IsDeleted,
                    CreatedBy = item.CreatedBy,
                    CreatedDate = item.CreatedDate,
                    UpdateBy = item.UpdateBy,
                    UpdateDate = item.UpdateDate,
                    DeletedBy = item.DeletedBy,
                    DeletedDate = item.DeletedDate,
                }).ToList();

                return new Response<List<CategoryDto>>
                {
                    isSuccess = true,
                    code = "Success",
                    data = data
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<CategoryDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<CategoryDto>> GetCategoryById(int Id)
        {
            try
            {
                DBContext.Models.Category? category = await _context.Categories.Where(x => x.CategoryId == Id).Select(x => x).FirstOrDefaultAsync();

                if (category != null)
                {
                    CategoryDto CD = new()
                    {
                        CategoryId = category.CategoryId,
                        CategoryName = category.CategoryName,
                        ShopTypeId = category.ShopTypeId,
                        SortOrder = category.SortOrder,
                        ParentId = category.ParentId,
                        IsActive = category.IsActive,
                        IsDeleted = category.IsDeleted,
                        CreatedBy = category.CreatedBy,
                        CreatedDate = category.CreatedDate,
                        UpdateBy = category.UpdateBy,
                        UpdateDate = category.UpdateDate,
                        DeletedBy = category.DeletedBy,
                        DeletedDate = category.DeletedDate,
                    };
                    return new Response<CategoryDto> { isSuccess = true, code = "Success", data = CD };
                }

                return new Response<CategoryDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<CategoryDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<List<CategoryDto>>> GetCategoryByShopTypeId(int ShopTypeId)
        {
            try
            {
                List<DBContext.Models.Category> categories = await _context.Categories
                    .Where(x => x.ShopTypeId == ShopTypeId && x.IsDeleted == false)
                    .ToListAsync();

                List<CategoryDto> data = categories.Select(item => new CategoryDto()
                {
                    CategoryId = item.CategoryId,
                    CategoryName = item.CategoryName,
                    ShopTypeId = item.ShopTypeId,
                    SortOrder = item.SortOrder,
                    ParentId = item.ParentId,
                    IsActive = item.IsActive,
                    IsDeleted = item.IsDeleted,
                    CreatedBy = item.CreatedBy,
                    CreatedDate = item.CreatedDate,
                }).ToList();

                return new Response<List<CategoryDto>>
                {
                    isSuccess = true,
                    code = "Success",
                    data = data
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<CategoryDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateCategory(CategoryDto _categoryDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_categoryDto == null || string.IsNullOrWhiteSpace(_categoryDto.CategoryName))
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Category details";
                    return res;
                }

                DBContext.Models.Category? CM = await _context.Categories.Where(x => x.CategoryId == _categoryDto.CategoryId).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Category ID";
                }
                else
                {
                    var categoryExists = await _context.Categories.Where(x => x.CategoryName == _categoryDto.CategoryName && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                    if (categoryExists != null && categoryExists.CategoryId != CM.CategoryId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Category Name already exists !!";
                        return res;
                    }

                    CM.CategoryName = _categoryDto.CategoryName ?? string.Empty;
                    CM.ShopTypeId = _categoryDto.ShopTypeId;
                    CM.SortOrder = _categoryDto.SortOrder;
                    CM.ParentId = _categoryDto.ParentId;
                    CM.IsActive = _categoryDto.IsActive;
                    CM.UpdateBy = username;
                    CM.UpdateDate = DateTime.Now;
                    _context.SaveChanges();

                    await LogActivity(username, "UPDATE_CATEGORY", "Categories", CM.CategoryId, $"Updated category details for: {CM.CategoryName}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Category Updated Successfully!";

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

        public override async Task<Response<string>> DeleteCategory(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Category ID";
                    return res;
                }

                DBContext.Models.Category? CM = await _context.Categories.Where(x => x.CategoryId == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This Category Not Available";
                    return res;
                }
                else
                {
                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
                    _context.SaveChanges();

                    await LogActivity(username, "DELETE_CATEGORY", "Categories", CM.CategoryId, $"Deleted category: {CM.CategoryName}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Category Deleted Successfully!";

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

        public override async Task<Response<string>> DeleteMultipleCategories(List<int> ids, string username)
        {
            Response<string> res = new();
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please select at least one category to delete.";
                    return res;
                }

                int successCount = 0;
                List<string> failures = new();

                foreach (var id in ids)
                {
                    var category = await _context.Categories.FindAsync(id);
                    if (category == null) continue;

                    var isLinkedToProduct = await _context.Products.AnyAsync(x => x.SubCategoryId == id && x.IsDeleted != true);
                    if (isLinkedToProduct)
                    {
                        failures.Add($"'{category.CategoryName}' is linked to active products");
                        continue;
                    }

                    category.IsDeleted = true;
                    category.DeletedBy = username;
                    category.DeletedDate = DateTime.Now;
                    successCount++;
                }

                if (successCount > 0)
                {
                    await _context.SaveChangesAsync();
                }

                if (failures.Count > 0)
                {
                    res.isSuccess = successCount > 0;
                    res.code = successCount > 0 ? "PartialSuccess" : "Error";
                    res.message = $"Deleted {successCount} category(s). Errors: " + string.Join("; ", failures);
                    return res;
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = $"Successfully deleted {successCount} category(s).";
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
