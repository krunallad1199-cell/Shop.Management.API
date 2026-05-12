using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Supplier;

namespace Shop.Management.Repository.Supplier
{
    public class Supplier : SupplierRepository<SupplierDto>, ISupplier
    {
        private readonly ILogger _logger;
        public Supplier(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }

        public override async Task<Response<string>> SaveSupplier(SupplierDto _SupplierDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_SupplierDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Supplier details";
                    return res;
                }

                var SupplierExists = await _context.Suppliers.Where(x => x.SupplierName == _SupplierDto.supplierName && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                if (SupplierExists != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Supplier Name already exists !!";
                    return res;
                }

                DBContext.Models.Supplier data = new()
                {
                    SupplierName = _SupplierDto.supplierName,
                    ContactPerson = _SupplierDto.contactPerson,
                    Phone = _SupplierDto.phone,
                    Email = _SupplierDto.email,
                    Address = _SupplierDto.address,
                    IsActive = _SupplierDto.isActive,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now,
                };

                _context.Suppliers.Add(data);
                _context.SaveChanges();

                await LogActivity(username, "CREATE_SUPPLIER", "Suppliers", data.SupplierId, $"Created supplier: {data.SupplierName}", null);

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Supplier Saved Successfully!";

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

        public override async Task<Response<List<SupplierDto>>> GetAllSupplier()
        {
            try
            {
                List<DBContext.Models.Supplier> List = await _context.Suppliers.Where(f=> f.IsDeleted == false).Select(cm => cm).ToListAsync();
                List<SupplierDto> data = List.Select(item => new SupplierDto()
                {
                    supplierId = item.SupplierId,
                    supplierName = item.SupplierName,
                    contactPerson = item.ContactPerson,
                    phone = item.Phone,
                    email = item.Email,
                    address = item.Address,
                    isActive = item.IsActive,
                    isDeleted = item.IsDeleted,
                    createdBy = item.CreatedBy,
                    createdDate = item.CreatedDate,
                    updateBy = item.UpdateBy,
                    updateDate = item.UpdateDate,
                }).ToList();

                if (data.Count > 0)
                    return new Response<List<SupplierDto>>
                    {
                        isSuccess = true,
                        code = "Success",
                        data = data
                    };

                return new Response<List<SupplierDto>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<SupplierDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<SupplierDto>> GetSupplierById(int Id)
        {
            try
            {
                DBContext.Models.Supplier? Unit = await _context.Suppliers.Where(x => x.SupplierId == Id && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();

                if (Unit != null)
                {
                    SupplierDto CD = new()
                    {
                        supplierId = Unit.SupplierId,
                        supplierName = Unit.SupplierName,
                        contactPerson = Unit.ContactPerson,
                        phone = Unit.Phone,
                        email = Unit.Email,
                        address = Unit.Address,
                        isActive = Unit.IsActive,
                        isDeleted = Unit.IsDeleted,
                        createdBy = Unit.CreatedBy,
                        createdDate = Unit.CreatedDate,
                        updateBy = Unit.UpdateBy,
                        updateDate = Unit.UpdateDate,
                    };
                    return new Response<SupplierDto> { isSuccess = true, code = "Success", data = CD };
                }

                return new Response<SupplierDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<SupplierDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        public override async Task<Response<string>> UpdateSupplier(SupplierDto _SupplierDto, string username)
        {
            Response<string> res = new();
            try
            {
                if (_SupplierDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Supplier details";
                    return res;
                }

                DBContext.Models.Supplier? CM = await _context.Suppliers.Where(x => x.SupplierId == _SupplierDto.supplierId && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid SupplierId ID";
                }
                else
                {
                    var SupplierExists = await _context.Suppliers.Where(x => x.SupplierName == _SupplierDto.supplierName && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();
                    if (SupplierExists != null && SupplierExists.SupplierId != CM.SupplierId)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Supplier Name already exists !!";
                        return res;
                    }

                    CM.SupplierName = _SupplierDto.supplierName;
                    CM.ContactPerson = _SupplierDto.contactPerson;
                    CM.Phone = _SupplierDto.phone;
                    CM.Email = _SupplierDto.email;
                    CM.Address = _SupplierDto.address;
                    CM.IsActive = _SupplierDto.isActive;
                    CM.UpdateBy = username;
                    CM.UpdateDate = DateTime.Now;
                    _context.SaveChanges();

                    await LogActivity(username, "UPDATE_SUPPLIER", "Suppliers", CM.SupplierId, $"Updated supplier details for: {CM.SupplierName}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Supplier Updated Successfully!";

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

        public override async Task<Response<string>> DeleteSupplier(int Id, string username)
        {
            Response<string> res = new();
            try
            {
                if (Id == 0)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please Enter Valid Supplier ID";
                    return res;
                }

                DBContext.Models.Supplier? CM = await _context.Suppliers.Where(x => x.SupplierId == Id && x.IsDeleted == false).Select(x => x).FirstOrDefaultAsync();

                if (CM == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "This Supplier Not Available";
                    return res;
                }
                else
                {
                    CM.IsDeleted = true;
                    CM.DeletedBy = username;
                    CM.DeletedDate = DateTime.Now;
                    _context.SaveChanges();

                    await LogActivity(username, "DELETE_SUPPLIER", "Suppliers", CM.SupplierId, $"Deleted supplier: {CM.SupplierName}", null);
                }

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Supplier Deleted Successfully!";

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
