

namespace Shop.Management.Repository.Attribute
{
    //public class Attribute : AttributeRepository<AttributeDto>, IAttribute
    //{
    //    private readonly ILogger _logger;
    //    public Attribute(AppDbContext context, ILogger logger) : base(context, logger)
    //    {
        //    _logger = logger;
        //}


        //public override async Task<Response<string>> SaveAttribute(AttributeDto _attributeDto, string username)
        //{
        //    Response<string> res = new();
        //    try
        //    {
        //        if (_attributeDto == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Attribute details";
        //            return res;
        //        }

        //        var AttributeExists = await _context.Attributes.Where(x => x.Name == _attributeDto.name).Select(x => x).FirstOrDefaultAsync();
        //        if (AttributeExists != null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Unit Name already exists !!";
        //            return res;
        //        }

        //        DBContext.Models.Attribute data = new()
        //        {
        //            Name = _attributeDto.name,
        //        };

        //        _context.Attributes.Add(data);
        //        _context.SaveChanges();

        //        res.isSuccess = true;
        //        res.code = "Success";
        //        res.message = "Attribute Saved Successfully!";

        //        return res;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        res.isSuccess = false;
        //        res.code = "Error";
        //        res.message = ex.Message;
        //        return res;
        //    }
        //}

        //public override async Task<Response<List<AttributeDto>>> GetAllAttribute()
        //{
        //    try
        //    {
        //        List<DBContext.Models.Attribute> List = await _context.Attributes.Select(cm => cm).ToListAsync();
        //        List<AttributeDto> data = List.Select(item => new AttributeDto()
        //        {
        //            attributeId = item.AttributeId,
        //            name = item.Name,
        //        }).ToList();

        //        if (data.Count > 0)
        //            return new Response<List<AttributeDto>>
        //            {
        //                isSuccess = true,
        //                code = "Success",
        //                data = data
        //            };

        //        return new Response<List<AttributeDto>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        return new Response<List<AttributeDto>> { isSuccess = false, code = "Error", message = ex.Message };
        //    }
        //}

        //public override async Task<Response<AttributeDto>> GetByIdAttribute(int Id)
        //{
        //    try
        //    {
        //        DBContext.Models.Attribute? Unit = await _context.Attributes.Where(x => x.AttributeId == Id).Select(x => x).FirstOrDefaultAsync();

        //        if (Unit != null)
        //        {
        //            AttributeDto CD = new()
        //            {
        //                attributeId = Unit.AttributeId,
        //                name = Unit.Name,
        //            };
        //            return new Response<AttributeDto> { isSuccess = true, code = "Success", data = CD };
        //        }

        //        return new Response<AttributeDto> { isSuccess = false, code = "Error", message = "Please Enter Valid ID !!" };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        return new Response<AttributeDto> { isSuccess = false, code = "Error", message = ex.Message };
        //    }
        //}

        //public override async Task<Response<string>> UpdateAttribute(AttributeDto _attributeDto, string username)
        //{
        //    Response<string> res = new();
        //    try
        //    {
        //        if (_attributeDto == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Attribute details";
        //            return res;
        //        }

        //        DBContext.Models.Attribute? CM = await _context.Attributes.Where(x => x.AttributeId == _attributeDto.attributeId).Select(x => x).FirstOrDefaultAsync();

        //        if (CM == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Valid AttributeId ID";
        //        }
        //        else
        //        {
        //            var AttributeExists = await _context.Attributes.Where(x => x.Name == _attributeDto.name).Select(x => x).FirstOrDefaultAsync();
        //            if (AttributeExists != null && AttributeExists.AttributeId != CM.AttributeId)
        //            {
        //                res.isSuccess = false;
        //                res.code = "Error";
        //                res.message = "Unit Name already exists !!";
        //                return res;
        //            }

        //            CM.Name = _attributeDto.name;
        //            _context.SaveChanges();
        //        }

        //        res.isSuccess = true;
        //        res.code = "Success";
        //        res.message = "Attribute Updated Successfully!";

        //        return res;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        res.isSuccess = false;
        //        res.code = "Error";
        //        res.message = ex.Message;
        //        return res;
        //    }
        //}

        //public override async Task<Response<string>> DeleteAttribute(int Id, string username)
        //{
        //    Response<string> res = new();
        //    try
        //    {
        //        if (Id == 0)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Valid Attribute ID";
        //            return res;
        //        }

        //        DBContext.Models.Attribute? CM = await _context.Attributes.Where(x => x.AttributeId == Id).Select(x => x).FirstOrDefaultAsync();

        //        if (CM == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "This Attribute Not Available";
        //            return res;
        //        }
        //        else
        //        {
        //            _context.Attributes.Remove(CM);
        //            _context.SaveChanges();
        //        }

        //        res.isSuccess = true;
        //        res.code = "Success";
        //        res.message = "Attribute Deleted Successfully!";

        //        return res;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        res.isSuccess = false;
        //        res.code = "Error";
        //        res.message = ex.Message;
        //        return res;
        //    }
        //}
   // }
}
