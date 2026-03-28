using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.UnitType;

namespace Shop.Management.Repository.UnitType
{
    public class UnitType : UnitTypeRepository<UnitTypeDto>, IUnitType
    {
        private readonly ILogger _logger;
        public UnitType(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }

        public override async Task<Response<string>> SaveUnitType(UnitTypeDto _unitTypeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_unitTypeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter UnitType details";
                    return res;
                }

                var unitTypeExists = await _context.UnitTypes.Where(x => x.Name == _unitTypeDto.name && x.IsDeleted != true).Select(x => x).FirstOrDefaultAsync();
                if (unitTypeExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Shop Name already exists !!";
                    return res;
                }

                DBContext.Models.UnitType data = new()
                {
                    Name = _unitTypeDto.name,
                    Description = _unitTypeDto.description,
                    IsActive = _unitTypeDto.isActive ?? true,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now,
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

        public override async Task<Response<List<UnitTypeDto>>> GetAllUnitType()
        {
            try
            {
                List<DBContext.Models.UnitType> List = await _context.UnitTypes.Where(x => x.IsDeleted == false).Select(cm => cm).ToListAsync();
                List<UnitTypeDto> data = List.Select(item => new UnitTypeDto()
                {
                    unitTypeId = item.UnitTypeId,
                    name = item.Name,
                    description = item.Description,
                    isActive = item.IsActive,
                }).ToList();

                return new Response<List<UnitTypeDto>>
                {
                    isSuccess = true,
                    code = "Success",
                    data = data
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<UnitTypeDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<UnitTypeDto>> GetByIdUnitType(int Id)
        {
            try
            {
                DBContext.Models.UnitType? Unit = await _context.UnitTypes.Where(x => x.UnitTypeId == Id).Select(x => x).FirstOrDefaultAsync();

                if (Unit != null)
                {
                    UnitTypeDto CD = new()
                    {
                        unitTypeId = Unit.UnitTypeId,
                        name = Unit.Name,
                        description = Unit.Description,
                        isActive = Unit.IsActive,
                    };
                    return new Response<UnitTypeDto> { isSuccess = true, code = "Success", data = CD };
                }

                return new Response<UnitTypeDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<UnitTypeDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateUnitType(UnitTypeDto _unitTypeDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_unitTypeDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter UnitType details";
                    return res;
                }

                DBContext.Models.UnitType? CM = await _context.UnitTypes.Where(x => x.UnitTypeId == _unitTypeDto.unitTypeId).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid UnitTypeId ID";
                }
                else
                {
                    var unitTypeExists = await _context.UnitTypes.Where(x => x.Name == _unitTypeDto.name && x.IsDeleted != true).Select(x => x).FirstOrDefaultAsync();
                    if (unitTypeExists != null && unitTypeExists.UnitTypeId != CM.UnitTypeId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Shop Name already exists !!";
                        return res;
                    }

                    CM.Name = _unitTypeDto.name;
                    CM.Description = _unitTypeDto.description;
                    CM.IsActive = _unitTypeDto.isActive ?? true;
                    CM.UpdateBy = username;
                    CM.UpdateDate = DateTime.Now;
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

        public override async Task<Response<string>> DeleteUnitType(int Id, string username)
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
                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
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

        public override async Task<Response<string>> DeleteMultipleUnitTypes(List<int> ids, string username)
        {
            Response<string> res = new();
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please select at least one unit type to delete.";
                    return res;
                }

                int successCount = 0;

                foreach (var id in ids)
                {
                    var unitType = await _context.UnitTypes.FindAsync(id);
                    if (unitType == null) continue;

                    unitType.IsDeleted = true;
                    unitType.DeletedBy = username;
                    unitType.DeletedDate = DateTime.Now;
                    successCount++;
                }

                if (successCount > 0)
                {
                    await _context.SaveChangesAsync();
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = $"Successfully deleted {successCount} unit type(s).";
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
