using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopTypeAttribute;
using Shop.Management.Repository.ShopTypeAttributeAttribute;



namespace Shop.Management.Repository.ShopTypeAttribute
{
//    public class ShopTypeAttribute : ShopTypeAttributeRepository<ShopTypeAttributeDto>, IShopTypeAttributeRepository
//    {
//        private readonly ILogger _logger;
//        public ShopTypeAttribute(AppDbContext context, ILogger logger) : base(context, logger)
//        {
//            _logger = logger;
//        }


//        public override async Task<Response<string>> SaveShopTypeAttribute(ShopTypeAttributeDto _shopAttributeDto, string username)
//        {
//            Response<string> res = new();
//            try
//            {
//                if (_shopAttributeDto == null)
//                {
//                    res.isSuccess = false;
//                    res.code = "Error";
//                    res.message = "Please Enter ShopTypeAttribute details";
//                    return res;
//                }

//                var shopTypeExists = await _context.ShopTypes.Where(x => x.ShopTypeId == _shopAttributeDto.shopTypeId).Select(x => x).FirstOrDefaultAsync();
//                if (shopTypeExists != null)
//                {
//                    res.isSuccess = false;
//                    res.code = "Error";
//                    res.message = "ShopTypeAttribute already exists !!";
//                    return res;
//                }

//                DBContext.Models.ShopTypeAttribute data = new()
//                {
//                    AttributeId = _shopAttributeDto.id,
//                };

//                _context.ShopTypeAttributes.Add(data);
//                _context.SaveChanges();

//                res.isSuccess = true;
//                res.code = "Success";
//                res.message = "Shop Type Attribute Saved Successfully!";

//                return res;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
//                res.isSuccess = false;
//                res.code = "Error";
//                res.message = ex.Message;
//                return res;
//            }
//        }

//        public override async Task<Response<List<ShopTypeAttributeDto>>> GetAllShopTypeAttribute()
//        {
//            try
//            {
//                List<DBContext.Models.ShopTypeAttribute> List = await _context.ShopTypeAttributes.Select(cm => cm).ToListAsync();
//                List<ShopTypeAttributeDto> data = List.Select(item => new ShopTypeAttributeDto()
//                {
//                    id = item.Id,
//                }).ToList();

//                if (data.Count > 0)
//                    return new Response<List<ShopTypeAttributeDto>>
//                    {
//                        isSuccess = true,
//                        code = "Success",
//                        data = data
//                    };

//                return new Response<List<ShopTypeAttributeDto>> { isSuccess = false, code = "Error", message = "ShopTypes Not Available !!" };

//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
//                return new Response<List<ShopTypeAttributeDto>> { isSuccess = false, code = "Error", message = ex.Message };
//            }
//        }

//        public override async Task<Response<ShopTypeAttributeDto>> GetByIdShopTypeAttribute(int Id)
//        {
//            try
//            {
//                DBContext.Models.ShopTypeAttribute? shopTypeAttribute = await _context.ShopTypeAttributes.Where(x => x.Id == Id).Select(x => x).FirstOrDefaultAsync();

//                if (shopTypeAttribute != null)
//                {
//                    ShopTypeAttributeDto CD = new()
//                    {
//                        id = shopTypeAttribute.Id,
//                    };
//                    return new Response<ShopTypeAttributeDto> { isSuccess = true, code = "Success", data = CD };
//                }

//                return new Response<ShopTypeAttributeDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
//                return new Response<ShopTypeAttributeDto> { isSuccess = false, code = "Error", message = ex.Message };
//            }
//        }

//        public override async Task<Response<string>> UpdateShopTypeAttribute(ShopTypeAttributeDto _shopAttributeDto, string username)
//        {
//            Response<string> res = new();
//            try
//            {
//                if (_shopAttributeDto == null)
//                {
//                    res.isSuccess = false;
//                    res.code = "Error";
//                    res.message = "Please Enter ShopTypeAttribute details";
//                    return res;
//                }

//                DBContext.Models.ShopTypeAttribute? CM = await _context.ShopTypeAttributes.Where(x => x.Id == _shopAttributeDto.id).Select(x => x).FirstOrDefaultAsync();

//                if (CM == null)
//                {
//                    res.isSuccess = false;
//                    res.code = "Error";
//                    res.message = "Please Enter Valid ShopTypeAttributeDto ID";
//                }
//                else
//                {
//                    var shopAttributeDtoExists = await _context.ShopTypeAttributes.Where(x => x.Id == _shopAttributeDto.id).Select(x => x).FirstOrDefaultAsync();
//                    if (shopAttributeDtoExists != null && shopAttributeDtoExists.Id != CM.Id)
//                    {
//                        res.isSuccess = false;
//                        res.code = "Error";
//                        res.message = "ShopTypeAttributeDto already exists !!";
//                        return res;
//                    }

//                    CM.Id = _shopAttributeDto.id;
                   
//                    _context.SaveChanges();
//                }

//                res.isSuccess = true;
//                res.code = "Success";
//                res.message = "ShopTypeAttributeDto Updated Successfully!";

//                return res;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
//                res.isSuccess = false;
//                res.code = "Error";
//                res.message = ex.Message;
//                return res;
//            }
//        }

//        public override async Task<Response<string>> DeleteShopTypeAttribute(int Id, string username)
//        {
//            Response<string> res = new();
//            try
//            {
//                if (Id == 0)
//                {
//                    res.isSuccess = false;
//                    res.code = "Error";
//                    res.message = "Please Enter Valid ShopTypeAttributeDto ID";
//                    return res;
//                }

//                DBContext.Models.ShopTypeAttribute? CM = await _context.ShopTypeAttributes.Where(x => x.Id == Id).Select(x => x).FirstOrDefaultAsync();

//                if (CM == null)
//                {
//                    res.isSuccess = false;
//                    res.code = "Error";
//                    res.message = "This ShopTypeAttribute Not Available";
//                    return res;
//                }
//                else
//                {
//                    _context.ShopTypeAttributes.Remove(CM);
//                    _context.SaveChanges();
//                }

//                res.isSuccess = true;
//                res.code = "Success";
//                res.message = "Shop Attribute Deleted Successfully!";

//                return res;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
//                res.isSuccess = false;
//                res.code = "Error";
//                res.message = ex.Message;
//                return res;
//            }
//        }
//    }
}
