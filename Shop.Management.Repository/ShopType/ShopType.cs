using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopType;
using Shop.Management.Entity.ShopTypeAttribute;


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

                var ShopTypeExists = await _context.ShopTypes.Where(x => x.Name == _shopTypeDto.name && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                if (ShopTypeExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Shop Type Name already exists !!";
                    return res;
                }

                DBContext.Models.ShopType data = new()
                {
                    Name = _shopTypeDto.name,
                    Description = _shopTypeDto.description,
                    IsActive = _shopTypeDto.isActive ?? true,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now,
                };

                _context.ShopTypes.Add(data);
                await _context.SaveChangesAsync();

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
                var shopTypes = await _context.ShopTypes.Where(x => x.IsDeleted == false).ToListAsync();
                
                // 1. Fetch all active mappings
                var mappings = await _context.ShopTypeAttributes
                    .Where(sta => sta.IsDeleted != true)
                    .ToListAsync();

                // 2. Fetch active attribute definitions for those mappings
                var attributeIds = mappings.Select(m => m.AttributeId).Distinct().ToList();
                var attributes = await _context.Attributes
                    .Where(a => attributeIds.Contains(a.AttributeId) && a.IsDeleted != true)
                    .ToListAsync();

                // 3. Join in-memory for maximum resilience
                var allMappings = mappings.Select(m => {
                    var attr = attributes.FirstOrDefault(a => a.AttributeId == m.AttributeId);
                    if (attr == null) return null;
                    return new ShopTypeAttributeDto
                    {
                        id = m.Id,
                        shopTypeId = m.ShopTypeId ?? 0,
                        attributeId = m.AttributeId ?? 0,
                        attributeName = attr.Name,
                        dataType = attr.DataType,
                        isRequired = m.IsRequired ?? false
                    };
                }).Where(x => x != null).Cast<ShopTypeAttributeDto>().ToList();

                List<ShopTypeDto> data = shopTypes.Select(item => new ShopTypeDto()
                {
                    shopTypeId = item.ShopTypeId,
                    name = item.Name,
                    description = item.Description,
                    isActive = item.IsActive,
                    isDeleted = item.IsDeleted,
                    createdBy = item.CreatedBy,
                    createdDate = item.CreatedDate,
                    updateBy = item.UpdateBy,
                    updateDate = item.UpdateDate,
                    deletedBy = item.DeletedBy,
                    deletedDate = item.DeletedDate,
                    attributes = allMappings.Where(m => m.shopTypeId == item.ShopTypeId).ToList()
                }).ToList();

                return new Response<List<ShopTypeDto>>
                {
                    isSuccess = true,
                    code = "Success",
                    data = data
                };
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
                DBContext.Models.ShopType? Unit = await _context.ShopTypes.Where(x => x.ShopTypeId == Id).FirstOrDefaultAsync();

                if (Unit != null)
                {
                    // 1. Fetch all active mappings for THIS shop type
                    var mappings = await _context.ShopTypeAttributes
                        .Where(sta => sta.ShopTypeId == Id && sta.IsDeleted != true)
                        .ToListAsync();

                    // 2. Fetch active attribute definitions for those mappings
                    var attributeIds = mappings.Select(m => m.AttributeId).Distinct().ToList();
                    var attributesList = await _context.Attributes
                        .Where(a => attributeIds.Contains(a.AttributeId) && a.IsDeleted != true)
                        .ToListAsync();

                    // 3. Join in-memory for maximum resilience
                    var shopAttributes = mappings.Select(m => {
                        var attr = attributesList.FirstOrDefault(a => a.AttributeId == m.AttributeId);
                        if (attr == null) return null;
                        return new ShopTypeAttributeDto
                        {
                            id = m.Id,
                            shopTypeId = m.ShopTypeId ?? 0,
                            attributeId = m.AttributeId ?? 0,
                            attributeName = attr.Name,
                            dataType = attr.DataType,
                            isRequired = m.IsRequired ?? false
                        };
                    }).Where(x => x != null).Cast<ShopTypeAttributeDto>().ToList();

                    ShopTypeDto CD = new()
                    {
                        shopTypeId = Unit.ShopTypeId,
                        name = Unit.Name,
                        description = Unit.Description,
                        isActive = Unit.IsActive,
                        isDeleted = Unit.IsDeleted,
                        createdBy = Unit.CreatedBy,
                        createdDate = Unit.CreatedDate,
                        updateBy = Unit.UpdateBy,
                        updateDate = Unit.UpdateDate,
                        deletedBy = Unit.DeletedBy,
                        deletedDate = Unit.DeletedDate,
                        attributes = shopAttributes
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
                    var ShopTypeExists = await _context.ShopTypes.Where(x => x.Name == _shopTypeDto.name && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                    if (ShopTypeExists != null && ShopTypeExists.ShopTypeId != CM.ShopTypeId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Shop Type Name already exists !!";
                        return res;
                    }

                    CM.Name = _shopTypeDto.name;
                    CM.Description = _shopTypeDto.description;
                    CM.IsActive = _shopTypeDto.isActive ?? true;
                    CM.UpdateBy = username;
                    CM.UpdateDate = DateTime.Now;
                    await _context.SaveChangesAsync();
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
                    // Check Dependencies
                    var isLinkedToShop = await _context.Shops.AnyAsync(x => x.ShopTypeId == Id);
                    if (isLinkedToShop)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Cannot delete: This Shop Type is currently linked to one or more Shops.";
                        return res;
                    }

                    var isLinkedToAttribute = await _context.ShopTypeAttributes.AnyAsync(x => x.ShopTypeId == Id);
                    if (isLinkedToAttribute)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Cannot delete: This Shop Type has Attribute mappings defined.";
                        return res;
                    }

                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Shop Type Deleted Successfully!";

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

        public override async Task<Response<string>> DeleteMultipleShopTypes(List<int> ids, string username)
        {
            Response<string> res = new();
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please select at least one shop type to delete.";
                    return res;
                }

                int successCount = 0;
                List<string> failures = new();

                foreach (var id in ids)
                {
                    var shopType = await _context.ShopTypes.FindAsync(id);
                    if (shopType == null)
                    {
                        failures.Add($"ID {id}: Not found.");
                        continue;
                    }

                    // Check Dependencies
                    var isLinkedToShop = await _context.Shops.AnyAsync(x => x.ShopTypeId == id);
                    if (isLinkedToShop)
                    {
                        failures.Add($"'{shopType.Name}': Linked to active Shops.");
                        continue;
                    }

                    var isLinkedToAttribute = await _context.ShopTypeAttributes.AnyAsync(x => x.ShopTypeId == id);
                    if (isLinkedToAttribute)
                    {
                        failures.Add($"'{shopType.Name}': Has Attribute mappings.");
                        continue;
                    }

                    // Soft Delete
                    shopType.IsDeleted = true;
                    shopType.DeletedBy = username;
                    shopType.DeletedDate = DateTime.Now;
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
                    res.message = $"Deleted {successCount} item(s). Errors: " + string.Join("; ", failures);
                    return res;
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = $"Successfully deleted {successCount} shop types.";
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
