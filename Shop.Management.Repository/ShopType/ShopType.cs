using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopType;


namespace Shop.Management.Repository.ShopType
{
    public class ShopType : ShopTypeRepository<ShopTypeDto>, IShopType
    {
        private readonly ILogger _logger;
        public ShopType(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }


        public override async Task<Response<string>> SaveShopType(ShopTypeDto _shopTypeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_shopTypeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter ShopType details";
                    return res;
                }

                var ShopTypeExists = await _context.ShopTypes.Where(x => x.Name == _shopTypeDto.name).Select(x => x).FirstOrDefaultAsync();
                if (ShopTypeExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Unit Name already exists !!";
                    return res;
                }

                DBContext.Models.ShopType data = new()
                {
                    Name = _shopTypeDto.name,
                };

                _context.ShopTypes.Add(data);
                _context.SaveChanges();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "ShopType Saved Successfully!";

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

        public override async Task<Response<List<ShopTypeDto>>> GetAllShopType()
        {
            try
            {
                List<DBContext.Models.ShopType> List = await _context.ShopTypes.Select(cm => cm).ToListAsync();
                List<ShopTypeDto> data = List.Select(item => new ShopTypeDto()
                {
                    shopTypeId = item.ShopTypeId,
                    name = item.Name,
                    createdBy = item.CreatedBy,
                    createdDate = item.CreatedDate,
                    deletedBy = item.DeletedBy,
                    deletedDate = item.DeletedDate,
                    isDeleted = item.IsDeleted,
                    updateBy = item.UpdateBy,
                    updateDate = item.UpdateDate,
                }).ToList();

                if (data.Count > 0)
                    return new Response<List<ShopTypeDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = data
                    };

                return new Response<List<ShopTypeDto>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<ShopTypeDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<ShopTypeDto>> GetShopTypeById(int Id)
        {
            try
            {
                DBContext.Models.ShopType? Unit = await _context.ShopTypes.Where(x => x.ShopTypeId == Id).Select(x => x).FirstOrDefaultAsync();

                if (Unit != null)
                {
                    ShopTypeDto CD = new()
                    {
                        shopTypeId = Unit.ShopTypeId,
                        name = Unit.Name,
                        createdBy = Unit.CreatedBy,
                        createdDate = Unit.CreatedDate,
                        deletedBy = Unit.DeletedBy,
                        deletedDate = Unit.DeletedDate,
                        isDeleted = Unit.IsDeleted,
                        updateBy = Unit.UpdateBy,
                        updateDate = Unit.UpdateDate,
                    };
                    return new Response<ShopTypeDto> { isSuccess = true, code = "Success", data = CD };
                }

                return new Response<ShopTypeDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<ShopTypeDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateShopType(ShopTypeDto _shopTypeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_shopTypeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter ShopType details";
                    return res;
                }

                DBContext.Models.ShopType? CM = await _context.ShopTypes.Where(x => x.ShopTypeId == _shopTypeDto.shopTypeId).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid ShopTypeId ID";
                }
                else
                {
                    var ShopTypeExists = await _context.ShopTypes.Where(x => x.Name == _shopTypeDto.name).Select(x => x).FirstOrDefaultAsync();
                    if (ShopTypeExists != null && ShopTypeExists.ShopTypeId != CM.ShopTypeId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Unit Name already exists !!";
                        return res;
                    }

                    CM.Name = _shopTypeDto.name;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "ShopType Updated Successfully!";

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

        public override async Task<Response<string>> DeleteShopType(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid ShopType ID";
                    return res;
                }

                DBContext.Models.ShopType? CM = await _context.ShopTypes.Where(x => x.ShopTypeId == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This ShopType Not Available";
                    return res;
                }
                else
                {
                    _context.ShopTypes.Remove(CM);
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "ShopType Deleted Successfully!";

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
