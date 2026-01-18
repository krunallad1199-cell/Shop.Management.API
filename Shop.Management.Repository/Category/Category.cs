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
                    res.message = "Please Enter UnitType details";
                    return res;
                }

                var unitTypeExists = await _context.UnitTypes.Where(x => x.Name == _categoryDto.CategoryName).Select(x => x).FirstOrDefaultAsync();
                if (unitTypeExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Unit Name already exists !!";
                    return res;
                }

                DBContext.Models.UnitType data = new()
                {
                    Name = _categoryDto.CategoryName,
                    //Description = _categoryDto.description,
                };

                _context.UnitTypes.Add(data);
                _context.SaveChanges();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "UnitType Saved Successfully!";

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
                DBContext.Models.UnitType? Unit = await _context.UnitTypes.Where(x => x.UnitTypeId == Id).Select(x => x).FirstOrDefaultAsync();

                if (Unit != null)
                {
                    CategoryDto CD = new()
                    {
                        CategoryId = Unit.UnitTypeId,
                        CategoryName = Unit.Name,
                       // description = Unit.Description,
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
                    res.message = "Please Enter UnitType details";
                    return res;
                }

                DBContext.Models.UnitType? CM = await _context.UnitTypes.Where(x => x.UnitTypeId == _categoryDto.CategoryId).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid UnitTypeId ID";
                }
                else
                {
                    var unitTypeExists = await _context.UnitTypes.Where(x => x.Name == _categoryDto.CategoryName).Select(x => x).FirstOrDefaultAsync();
                    if (unitTypeExists != null && unitTypeExists.UnitTypeId != CM.UnitTypeId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Unit Name already exists !!";
                        return res;
                    }

                    CM.Name = _categoryDto.CategoryName;
                   // CM.Description = _categoryDto.description;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "UnitType Updated Successfully!";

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
                    res.message = "Please Enter Valid UnitType ID";
                    return res;
                }

                DBContext.Models.UnitType? CM = await _context.UnitTypes.Where(x => x.UnitTypeId == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This UnitType Not Available";
                    return res;
                }
                else
                {
                    _context.UnitTypes.Remove(CM);
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "UnitType Deleted Successfully!";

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
