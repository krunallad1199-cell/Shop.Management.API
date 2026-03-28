using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.SubProductCategory;

namespace Shop.Management.Repository.SubProductCategory
{
    public class SubProductCategory : SubProductCategoryRepository<SubProductCategoryDto>, ISubProductCategory
    {
        private readonly ILogger _logger;
        public SubProductCategory(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }

        public override async Task<Response<string>> SaveSubProductCategory(SubProductCategoryDto _SubProductCategoryDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_SubProductCategoryDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter SubProductCategory details";
                    return res;
                }

                var SubProductCategoryExists = await _context.SubProductCategories.Where(x => x.SubCategoryName == _SubProductCategoryDto.subCategoryName && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                if (SubProductCategoryExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Sub Category Name already exists !!";
                    return res;
                }

                DBContext.Models.SubProductCategory data = new()
                {
                    SubCategoryName = _SubProductCategoryDto.subCategoryName,
                    CategoryId = _SubProductCategoryDto.categoryId,
                    IsActive = _SubProductCategoryDto.isActive,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now,

                };

                _context.SubProductCategories.Add(data);
                _context.SaveChanges();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Sub Product Category Saved Successfully!";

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

        public override async Task<Response<List<SubProductCategoryDto>>> GetAllSubProductCategory()
        {
            try
            {
                List<DBContext.Models.SubProductCategory> List = await _context.SubProductCategories.Where(f => f.IsDeleted == false).Select(cm => cm).ToListAsync();
                List<SubProductCategoryDto> data = List.Select(item => new SubProductCategoryDto()
                {
                    subCategoryId = item.SubCategoryId,
                    subCategoryName = item.SubCategoryName,
                    categoryId = item.CategoryId,
                    isActive = item.IsActive,
                    isDeleted = item.IsDeleted,
                    createdBy = item.CreatedBy,
                    createdDate = item.CreatedDate,
                    updateBy = item.UpdateBy,
                    updatedDate = item.UpdatedDate,
                    deletedBy = item.DeletedBy,
                    deletedDate = item.DeletedDate,
                }).ToList();

                return new Response<List<SubProductCategoryDto>>
                {
                    isSuccess = true,
                    code = "Success",
                    data = data
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<SubProductCategoryDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<SubProductCategoryDto>> GetByIdSubProductCategory(int Id)
        {
            try
            {
                DBContext.Models.SubProductCategory? subCategory = await _context.SubProductCategories.Where(x => x.SubCategoryId == Id && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();

                if (subCategory != null)
                {
                    SubProductCategoryDto SPC = new()
                    {
                        subCategoryId = subCategory.SubCategoryId,
                        subCategoryName = subCategory.SubCategoryName,
                        categoryId = subCategory.CategoryId,
                        isActive = subCategory.IsActive,
                        isDeleted = subCategory.IsDeleted,
                        createdBy = subCategory.CreatedBy,
                        createdDate = subCategory.CreatedDate,
                        updateBy = subCategory.UpdateBy,
                        updatedDate = subCategory.UpdatedDate,
                        deletedBy = subCategory.DeletedBy,
                        deletedDate = subCategory.DeletedDate,
                    };
                    return new Response<SubProductCategoryDto> { isSuccess = true, code = "Success", data = SPC };
                }

                return new Response<SubProductCategoryDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<SubProductCategoryDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<List<SubProductCategoryDto>>> GetSubProductCategoryByCategoryId(int CategoryId)
        {
            try
            {
                List<DBContext.Models.SubProductCategory> subCategories = await _context.SubProductCategories
                    .Where(x => x.CategoryId == CategoryId && x.IsDeleted == false)
                    .ToListAsync();

                List<SubProductCategoryDto> data = subCategories.Select(item => new SubProductCategoryDto()
                {
                    subCategoryId = item.SubCategoryId,
                    subCategoryName = item.SubCategoryName,
                    categoryId = item.CategoryId,
                    isActive = item.IsActive,
                    isDeleted = item.IsDeleted,
                    createdBy = item.CreatedBy,
                    createdDate = item.CreatedDate,
                    updateBy = item.UpdateBy,
                    updatedDate = item.UpdatedDate,
                }).ToList();

                return new Response<List<SubProductCategoryDto>>
                {
                    isSuccess = true,
                    code = "Success",
                    data = data
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<SubProductCategoryDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateSubProductCategory(SubProductCategoryDto _SubProductCategoryDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_SubProductCategoryDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter SubProductCategory details";
                    return res;
                }

                DBContext.Models.SubProductCategory? CM = await _context.SubProductCategories.Where(x => x.SubCategoryId == _SubProductCategoryDto.subCategoryId && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid SubCategory ID";
                }
                else
                {
                    var SubProductCategoryExists = await _context.SubProductCategories.Where(x => x.SubCategoryName == _SubProductCategoryDto.subCategoryName && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                    if (SubProductCategoryExists != null && SubProductCategoryExists.SubCategoryId != CM.SubCategoryId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "SubCategory Name already exists !!";
                        return res;
                    }

                    CM.SubCategoryName = _SubProductCategoryDto.subCategoryName;
                    CM.CategoryId = _SubProductCategoryDto.categoryId;
                    CM.IsActive = _SubProductCategoryDto.isActive;
                    CM.UpdateBy = username;
                    CM.UpdatedDate = DateTime.Now;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "SubProductCategory Updated Successfully!";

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

        public override async Task<Response<string>> DeleteSubProductCategory(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid SubCategory ID";
                    return res;
                }

                DBContext.Models.SubProductCategory? CM = await _context.SubProductCategories.Where(x => x.SubCategoryId == Id && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This SubProductCategory Not Available";
                    return res;
                }
                else
                {
                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "SubProductCategory Deleted Successfully!";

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
