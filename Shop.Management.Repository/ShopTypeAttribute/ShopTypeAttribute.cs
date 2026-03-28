using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopTypeAttribute;


namespace Shop.Management.Repository.ShopTypeAttribute
{
    public class ShopTypeAttribute : ShopTypeAttributeRepository<ShopTypeAttributeDto>, IShopTypeAttribute
    {
        private readonly ILogger _logger;
        public ShopTypeAttribute(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }


        public override async Task<Response<string>> SaveShopTypeAttribute(ShopTypeAttributeDto _shopAttributeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_shopAttributeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter ShopTypeAttribute details";
                    return res;
                }

                var shopTypeExists = await _context.ShopTypes.AnyAsync(x => x.ShopTypeId == _shopAttributeDto.shopTypeId && !x.IsDeleted);
                if (!shopTypeExists)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Selected Shop Type does not exist!";
                    return res;
                }

                // Check if mapping already exists and is active
                var mappingExists = await _context.ShopTypeAttributes.AnyAsync(x => x.ShopTypeId == _shopAttributeDto.shopTypeId && x.AttributeId == _shopAttributeDto.attributeId && x.IsDeleted == false);
                if (mappingExists)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This attribute is already linked to this shop type!";
                    return res;
                }

                DBContext.Models.ShopTypeAttribute data = new()
                {
                    ShopTypeId = _shopAttributeDto.shopTypeId,
                    AttributeId = _shopAttributeDto.attributeId,
                    IsRequired = _shopAttributeDto.isRequired,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now
                };

                _context.ShopTypeAttributes.Add(data);
                await _context.SaveChangesAsync();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Shop Type Attribute Saved Successfully!";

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

        public override async Task<Response<List<ShopTypeAttributeDto>>> GetAllShopTypeAttribute()
        {
            try
            {
                List<DBContext.Models.ShopTypeAttribute> List = await _context.ShopTypeAttributes.Select(cm => cm).ToListAsync();
                List<ShopTypeAttributeDto> data = List.Select(item => new ShopTypeAttributeDto()
                {
                    id = item.Id,
                    shopTypeId = item.ShopTypeId,
                    attributeId = item.AttributeId,
                    isRequired = item.IsRequired ?? false
                }).ToList();

                if (data.Count > 0)
                    return new Response<List<ShopTypeAttributeDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = data
                    };

                return new Response<List<ShopTypeAttributeDto>> { isSuccess = false, code = "Error", message = "ShopTypes Not Available !!" };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<ShopTypeAttributeDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<List<ShopTypeAttributeDto>>> GetByIdShopTypeAttribute(int Id)
        {
            try
            {
                var attributes = await (from sta in _context.ShopTypeAttributes
                                     join a in _context.Attributes on sta.AttributeId equals a.AttributeId
                                     where sta.ShopTypeId == Id && sta.IsDeleted == false && a.IsDeleted == false
                                     select new ShopTypeAttributeDto
                                     {
                                         id = sta.Id,
                                         shopTypeId = sta.ShopTypeId,
                                         attributeId = sta.AttributeId,
                                         attributeName = a.Name,
                                         dataType = a.DataType,
                                         isRequired = sta.IsRequired ?? false,
                                         isActive = sta.IsActive ?? true
                                     }).ToListAsync();

                return new Response<List<ShopTypeAttributeDto>> 
                { 
                    isSuccess = true, 
                    code = "Success", 
                    data = attributes 
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<ShopTypeAttributeDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateShopTypeAttribute(ShopTypeAttributeDto _shopAttributeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_shopAttributeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter ShopTypeAttribute details";
                    return res;
                }

                DBContext.Models.ShopTypeAttribute? CM = await _context.ShopTypeAttributes.Where(x => x.Id == _shopAttributeDto.id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Shop Type Attribute Mapping not found!";
                }
                else
                {
                    CM.IsRequired = _shopAttributeDto.isRequired;
                    CM.UpdateBy = username;
                    CM.UpdateDate = DateTime.Now;
                    await _context.SaveChangesAsync();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Attribute Mapping Updated Successfully!";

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

        public override async Task<Response<string>> DeleteShopTypeAttribute(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid ShopType Attribute  ID";
                    return res;
                }

                DBContext.Models.ShopTypeAttribute? CM = await _context.ShopTypeAttributes.Where(x => x.Id == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This ShopType Attribute Not Available";
                    return res;
                }
                else
                {
                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
                    await _context.SaveChangesAsync();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "ShopType Attribute Deleted Successfully!";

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
