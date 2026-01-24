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

                var ShopExists = await _context.Shops.Where(x => x.Name == _shopDto.name).Select(x => x).FirstOrDefaultAsync();
                if (ShopExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Unit Name already exists !!";
                    return res;
                }

                DBContext.Models.Shop data = new()
                {
                    Name = _shopDto.name,
                };

                _context.Shops.Add(data);
                _context.SaveChanges();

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
                List<DBContext.Models.Shop> List = await _context.Shops.Select(cm => cm).ToListAsync();
                List<ShopDto> data = List.Select(item => new ShopDto()
                {
                    shopId = item.ShopId,
                    name = item.Name,
                }).ToList();

                if (data.Count > 0)
                    return new Response<List<ShopDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = data
                    };

                return new Response<List<ShopDto>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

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
                DBContext.Models.Shop? Unit = await _context.Shops.Where(x => x.ShopId == Id).Select(x => x).FirstOrDefaultAsync();

                if (Unit != null)
                {
                    ShopDto CD = new()
                    {
                        shopId = Unit.ShopId,
                        name = Unit.Name,
                    };
                    return new Response<ShopDto> { isSuccess = true, code = "Success", data = CD };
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
                    var ShopExists = await _context.Shops.Where(x => x.Name == _shopDto.name).Select(x => x).FirstOrDefaultAsync();
                    if (ShopExists != null && ShopExists.ShopId != CM.ShopId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Unit Name already exists !!";
                        return res;
                    }

                    CM.Name = _shopDto.name;
                    _context.SaveChanges();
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
                    _context.Shops.Remove(CM);
                    _context.SaveChanges();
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
    }
}
