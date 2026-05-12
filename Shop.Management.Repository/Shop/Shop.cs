using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;


namespace Shop.Management.Repository.Shop
{
    public class Shop : ShopRepository<ShopDto>, IShop
    {
        private readonly ILogger _logger;
        public Shop(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }

        public override async Task<Response<string>> SaveShop(ShopDto _shopDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_shopDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Shop details";
                    return res;
                }

                var ShopExists = await _context.Shops.Where(x => x.Name == _shopDto.name && x.IsDeleted != true).Select(x => x).FirstOrDefaultAsync();
                if (ShopExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Shop Name already exists !!";
                    return res;
                }

                DBContext.Models.Shop data = new()
                {
                    Name = _shopDto.name,
                    ShopTypeId = _shopDto.shopTypeId,
                    IsActive = _shopDto.isActive ?? true,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now
                };

                _context.Shops.Add(data);
                _context.SaveChanges();

                await LogActivity(username, "CREATE_SHOP", "Shops", data.ShopId, $"Created shop: {data.Name}", null);

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Shop Saved Successfully!";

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

        public override async Task<Response<List<ShopDto>>> GetAllShop()
        {
            try
            {
                var list = await (from s in _context.Shops
                                  join st in _context.ShopTypes on s.ShopTypeId equals st.ShopTypeId into gj
                                  from subSt in gj.DefaultIfEmpty()
                                  select new ShopDto()
                                  {
                                      shopId = s.ShopId,
                                      name = s.Name,
                                      shopTypeId = s.ShopTypeId,
                                      shopTypeName = subSt != null ? subSt.Name : "General",
                                      isActive = s.IsActive,
                                      isDeleted = s.IsDeleted
                                  }).ToListAsync();

                return new Response<List<ShopDto>>
                {
                    isSuccess = true,
                    code = "Success",
                    data = list
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<ShopDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<ShopDto>> GetShopById(int Id)
        {
            try
            {
                var shop = await (from s in _context.Shops
                                  join st in _context.ShopTypes on s.ShopTypeId equals st.ShopTypeId into gj
                                  from subSt in gj.DefaultIfEmpty()
                                  where s.ShopId == Id
                                  select new ShopDto()
                                  {
                                      shopId = s.ShopId,
                                      name = s.Name,
                                      shopTypeId = s.ShopTypeId,
                                      shopTypeName = subSt != null ? subSt.Name : "General",
                                      isActive = s.IsActive,
                                      isDeleted = s.IsDeleted
                                  }).FirstOrDefaultAsync();

                if (shop != null)
                {
                    return new Response<ShopDto> { isSuccess = true, code = "Success", data = shop };
                }

                return new Response<ShopDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<ShopDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateShop(ShopDto _shopDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_shopDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Shop details";
                    return res;
                }

                DBContext.Models.Shop? CM = await _context.Shops.Where(x => x.ShopId == _shopDto.shopId).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid ShopId ID";
                }
                else
                {
                    var ShopExists = await _context.Shops.Where(x => x.Name == _shopDto.name && x.IsDeleted != true).Select(x => x).FirstOrDefaultAsync();
                    if (ShopExists != null && ShopExists.ShopId != CM.ShopId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Shop Name already exists !!";
                        return res;
                    }

                    CM.Name = _shopDto.name;
                    CM.ShopTypeId = _shopDto.shopTypeId;
                    CM.IsActive = _shopDto.isActive ?? true;
                    CM.UpdateBy = username;
                    CM.UpdateDate = DateTime.Now;
                    _context.SaveChanges();

                    await LogActivity(username, "UPDATE_SHOP", "Shops", CM.ShopId, $"Updated shop details for: {CM.Name}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Shop Updated Successfully!";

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

        public override async Task<Response<string>> DeleteShop(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Shop ID";
                    return res;
                }

                DBContext.Models.Shop? CM = await _context.Shops.Where(x => x.ShopId == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This Shop Not Available";
                    return res;
                }
                else
                {
                    CM.IsDeleted = true;
                    CM.DeletedDate = DateTime.Now;
                    CM.DeletedBy = username;
                    _context.SaveChanges();
                    await LogActivity(username, "DELETE_SHOP", "Shops", CM.ShopId, $"Deleted shop: {CM.Name}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Shop Deleted Successfully!";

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

        public override async Task<Response<string>> DeleteMultipleShops(List<int> ids, string username)
        {
            Response<string> res = new();
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please select at least one shop to delete.";
                    return res;
                }

                int successCount = 0;

                foreach (var id in ids)
                {
                    var shop = await _context.Shops.FindAsync(id);
                    if (shop == null) continue;

                    shop.IsDeleted = true;
                    shop.DeletedBy = username;
                    shop.DeletedDate = DateTime.Now;
                    successCount++;
                }

                if (successCount > 0)
                {
                    await _context.SaveChangesAsync();
                    await LogActivity(username, "DELETE_MULTIPLE_SHOPS", "Shops", null, $"Deleted {successCount} shops using bulk delete", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = $"Successfully deleted {successCount} shop(s).";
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
