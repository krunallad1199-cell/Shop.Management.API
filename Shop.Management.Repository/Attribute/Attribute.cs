using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Attribute;
using Shop.Management.Entity.Comman_Respons;

namespace Shop.Management.Repository.Attribute
{
    public class Attribute : AttributeRepository<AttributeDto>, IAttribute
    {
        private readonly ILogger _logger;
        public Attribute(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }


        public override async Task<Response<string>> SaveAttribute(AttributeDto _attributeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_attributeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Attribute details";
                    return res;
                }

                var AttributeExists = await _context.Attributes.Where(x => x.Name == _attributeDto.name && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                if (AttributeExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Attribute already exists !!";
                    return res;
                }

                DBContext.Models.Attribute data = new()
                {
                    Name = _attributeDto.name,
                    DataType = _attributeDto.dataType,
                    IsActive = _attributeDto.isActive ?? true
                };

                _context.Attributes.Add(data);
                _context.SaveChanges();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Attribute Saved Successfully!";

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

        public override async Task<Response<List<AttributeDto>>> GetAllAttribute()
        {
            try
            {
                List<DBContext.Models.Attribute> List = await _context.Attributes
                    .Where(x => x.IsDeleted == false)
                    .Select(cm => cm)
                    .ToListAsync();
                List<AttributeDto> data = List.Select(item => new AttributeDto()
                {
                    attributeId = item.AttributeId,
                    name = item.Name,
                    dataType = item.DataType,
                    isActive = item.IsActive,
                    isDeleted = item.IsDeleted
                }).ToList();

                if (data.Count > 0)
                    return new Response<List<AttributeDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = data
                    };

                return new Response<List<AttributeDto>> { isSuccess = false, code = "Error", message = "Attribute Data Not Available !!" };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<AttributeDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<AttributeDto>> GetByIdAttribute(int Id)
        {
            try
            {
                DBContext.Models.Attribute? Unit = await _context.Attributes.Where(x => x.AttributeId == Id).Select(x => x).FirstOrDefaultAsync();

                if (Unit != null)
                {
                    AttributeDto CD = new()
                    {
                        attributeId = Unit.AttributeId,
                        name = Unit.Name,
                        dataType = Unit.DataType,
                        isActive = Unit.IsActive
                    };
                    return new Response<AttributeDto> { isSuccess = true, code = "Success", data = CD };
                }

                return new Response<AttributeDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<AttributeDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateAttribute(AttributeDto _attributeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_attributeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Attribute details";
                    return res;
                }

                DBContext.Models.Attribute? CM = await _context.Attributes.Where(x => x.AttributeId == _attributeDto.attributeId).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid AttributeId ID";
                }
                else
                {
                    var AttributeExists = await _context.Attributes.Where(x => x.Name == _attributeDto.name && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                    if (AttributeExists != null && AttributeExists.AttributeId != CM.AttributeId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Attribute already exists !!";
                        return res;
                    }

                    CM.Name = _attributeDto.name;
                    CM.DataType = _attributeDto.dataType;
                    CM.IsActive = _attributeDto.isActive ?? CM.IsActive;
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Attribute Updated Successfully!";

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

        public override async Task<Response<string>> DeleteAttribute(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Attribute ID";
                    return res;
                }

                DBContext.Models.Attribute? CM = await _context.Attributes.Where(x => x.AttributeId == Id).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This Attribute Not Available";
                    return res;
                }
                else
                {
                    // Check Dependencies
                    var isLinkedToShopType = await _context.ShopTypeAttributes.AnyAsync(x => x.AttributeId == Id);
                    if (isLinkedToShopType)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Cannot delete: This attribute is linked to one or more Shop Types.";
                        return res;
                    }

                    var isLinkedToProduct = await _context.ProductAttributeValues.AnyAsync(x => x.AttributeId == Id);
                    if (isLinkedToProduct)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Cannot delete: This attribute is being used by one or more Products.";
                        return res;
                    }

                    // Soft Delete
                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
                    
                    _context.SaveChanges();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Attribute Deleted Successfully!";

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

        public override async Task<Response<string>> DeleteMultipleAttributes(List<int> ids, string username)
        {
            Response<string> res = new();
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please select at least one attribute to delete.";
                    return res;
                }

                int successCount = 0;
                List<string> failures = new();

                foreach (var id in ids)
                {
                    var attr = await _context.Attributes.FindAsync(id);
                    if (attr == null)
                    {
                        failures.Add($"ID {id}: Not found.");
                        continue;
                    }

                    // Check Dependencies
                    var isLinkedToShopType = await _context.ShopTypeAttributes.AnyAsync(x => x.AttributeId == id);
                    if (isLinkedToShopType)
                    {
                        failures.Add($"'{attr.Name}': Linked to one or more Shop Types.");
                        continue;
                    }

                    var isLinkedToProduct = await _context.ProductAttributeValues.AnyAsync(x => x.AttributeId == id);
                    if (isLinkedToProduct)
                    {
                        failures.Add($"'{attr.Name}': Used by one or more Products.");
                        continue;
                    }

                    // Soft Delete
                    attr.IsDeleted = true;
                    attr.DeletedBy = username;
                    attr.DeletedDate = DateTime.Now;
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
                res.message = $"Successfully deleted {successCount} attributes.";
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
