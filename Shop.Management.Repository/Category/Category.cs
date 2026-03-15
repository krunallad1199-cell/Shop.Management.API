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
                if (_categoryDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Categoreis details";
                    return res;
                }

                var categoreisExists = await _context.Categories.Where(x => x.CategoryName == _categoryDto.CategoryName).Select(x => x).FirstOrDefaultAsync();
                if (categoreisExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Category Name already exists !!";
                    return res;
                }

                DBContext.Models.Category categorydata = new()
                {
                    CategoryName = _categoryDto.CategoryName,
                };

                _context.Categories.Add(categorydata);
                _context.SaveChanges();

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
                List<DBContext.Models.Category> List = await _context.Categories.Select(cm => cm).ToListAsync();
                List<CategoryDto> data = List.Select(item => new CategoryDto()
                {
                    CategoryId = item.CategoryId,
                    CategoryName = item.CategoryName,
                    CreatedBy = item.CreatedBy,
                    CreatedDate = item.CreatedDate,
                    DeletedBy = item.DeletedBy,
                    DeletedDate = item.DeletedDate,
                    IsActive = item.IsDeleted,
                    IsDeleted = item.IsDeleted,
                    ParentId = item.ParentId,
                    ShopTypeId = item.ShopTypeId,
                    SortOrder = item.SortOrder,
                    UpdateBy = item.UpdateBy,
                    UpdateDate = item.UpdateDate,
                    //description = item.de,
                }).ToList();

                if (data.Count > 0)
                    return new Response<List<CategoryDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = data
                    };

                return new Response<List<CategoryDto>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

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

        public override async Task<Response<string>> UpdateCategory(CategoryDto _categoryDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_categoryDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Category details";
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
                    var categoryExists = await _context.Categories.Where(x => x.CategoryName == _categoryDto.CategoryName).Select(x => x).FirstOrDefaultAsync();
                    if (categoryExists != null && categoryExists.CategoryId != CM.CategoryId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Category Name already exists !!";
                        return res;
                    }

                    CM.CategoryName = _categoryDto.CategoryName;
                   // CM.Description = _categoryDto.description;
                    _context.SaveChanges();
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
                    _context.Categories.Remove(CM);
                    _context.SaveChanges();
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

    }
}
