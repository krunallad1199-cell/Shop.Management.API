using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Category;

namespace Shop.Management.Repository.Category
{
    public class Category : CategoryRepository<CategoryDto>, ICategory
    {
        private readonly ILogger _logger;
        public Category(AppDbContext context, ILogger logger) : base(context, logger) 
        {
            _logger = logger;
        }

        //public override async Task<Response<string>> SaveCollector(CollectorData _collectorData, string username)
        //{
        //    _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime}", "Started SaveCollector "+ _collectorData.ToString() + "", DateTime.Now);
        //    Response<string> res = new();
        //    try
        //    {
        //        if (_collectorData == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Collector details";
        //            return res;
        //        }

        //        var collectorExists = await _context.CollectorMasters.Where(x => x.CollectorName == _collectorData.collectorName).Select(x => x).FirstOrDefaultAsync();
        //        if (collectorExists != null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Collector Name already exists !!";
        //            return res;
        //        }

        //        //if (String.IsNullOrEmpty(_collectorData.createdBy))
        //        //    _collectorData.createdBy = username;

        //        CollectorMaster data = new()
        //        {
        //            CollectorName = _collectorData.collectorName,
        //            CollectorIp = _collectorData.collectorIp,
        //            DomainName = _collectorData.domainName,
        //            UserName = _collectorData.userName,
        //            Password = _collectorData.password.Encrypt(),
        //            IsEnabled = _collectorData.isEnabled,
        //            CreatedBy = username,
        //            CreatedAt = DateTime.Now,
        //            Isdeleted = false,
        //        };

        //        await _context.CollectorMasters.AddAsync(data);
        //        _context.SaveChanges();

        //        res.isSuccess = true;
        //        res.code = "Success";
        //        res.message = "Collector Saved Successfully!";

        //        _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime}", "Ended SaveCollector " + res.ToString() + "", DateTime.Now);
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

        //public override async Task<Response<List<CollectorData>>> GetAllActiveCollector()
        //{
        //    _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime}", "GetAllActiveCollector", DateTime.Now);
        //    try
        //    {
        //        List<CollectorMaster> List = await _context.CollectorMasters.Where(x => (x.Isdeleted == false || x.Isdeleted == null) && x.IsEnabled == true).Select(cm => cm).ToListAsync();
        //        List<CollectorData> data = new();

        //        //var data = await (from cm in _context.CollectorMasters select cm ).ToList().FirstOrDefaultAsync();

        //        foreach (var item in List)
        //        {
        //            CollectorData CD = new()
        //            {
        //                collectorId = item.CollectorId,
        //                collectorName = item.CollectorName,
        //                collectorIp = item.CollectorIp,
        //                domainName = item.DomainName,
        //                userName = item.UserName,
        //                password = item.Password.Decrypt(),
        //                isEnabled = item.IsEnabled,
        //                isDeleted = item.Isdeleted,
        //                createdBy = item.CreatedBy,
        //                updatedBy = item.UpdatedBy,
        //            };
        //            data.Add(CD);
        //        }

        //        if (List.Count > 0)
        //            return new Response<List<CollectorData>>
        //            {
        //                isSuccess = true,
        //                code = "Success",
        //                data = new List<CollectorData>(data)
        //            };

        //        return new Response<List<CollectorData>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        return new Response<List<CollectorData>> { isSuccess = false, code = "Error", message = ex.Message };
        //    }
        //}

        //public override async Task<Response<List<CollectorData>>> GetAllCollector()
        //{
        //    _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime}", "GetAllCollector", DateTime.Now);
        //    try
        //    {
        //        List<CollectorMaster> List = await _context.CollectorMasters.Select(cm => cm).ToListAsync();
        //        List<CollectorData> data = new();

        //        foreach (var item in List)
        //        {
        //            CollectorData CD = new()
        //            {
        //                collectorId = item.CollectorId,
        //                collectorName = item.CollectorName,
        //                collectorIp = item.CollectorIp,
        //                domainName = item.DomainName,
        //                userName = item.UserName,
        //                password = item.Password.Decrypt(),
        //                isEnabled = item.IsEnabled,
        //                isDeleted = item.Isdeleted,
        //                createdBy = item.CreatedBy,
        //                updatedBy = item.UpdatedBy,
        //                deletedBy = item.DeletedBy
        //            };
        //            data.Add(CD);
        //        }

        //        if (List.Count > 0)
        //            return new Response<List<CollectorData>>
        //            {
        //                isSuccess = true,
        //                code = "Success",
        //                data = new List<CollectorData>(data)
        //            };

        //        return new Response<List<CollectorData>> { isSuccess = false, code = "Error", message = "Data Not Available !!" };

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        return new Response<List<CollectorData>> { isSuccess = false, code = "Error", message = ex.Message };
        //    }
        //}

        //public override async Task<Response<CollectorData>> GetByIdCollector(int collectorId)
        //{
        //    _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime} ID="+ collectorId + "", "GetByIdCollector", DateTime.Now);
        //    try
        //    {
        //        CollectorMaster? Collector = await _context.CollectorMasters.Where(x => x.CollectorId == collectorId).Select(x => x).FirstOrDefaultAsync();

        //        if (Collector != null)
        //        {
        //            CollectorData CD = new()
        //            {
        //                collectorId = Collector.CollectorId,
        //                collectorName = Collector.CollectorName,
        //                collectorIp = Collector.CollectorIp,
        //                domainName = Collector.DomainName,
        //                userName = Collector.UserName,
        //                password = Collector.Password.Decrypt(),
        //                isEnabled = Collector.IsEnabled,
        //                isDeleted = Collector.Isdeleted,
        //                createdBy = Collector.CreatedBy,
        //                updatedBy = Collector.UpdatedBy,
        //                deletedBy = Collector.DeletedBy
        //            };
        //            return new Response<CollectorData> { isSuccess = true, code = "Success", data = CD };
        //        }

        //        return new Response<CollectorData> { isSuccess = false, code = "Error", message = "Please Enter Valid Collector ID !!" };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message + " \n" + ex.StackTrace);
        //        return new Response<CollectorData> { isSuccess = false, code = "Error", message = ex.Message };
        //    }
        //}

        //public override async Task<Response<string>> UpdateCollector(CollectorData _collectorData, string username)
        //{
        //    _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime}", "Started UpdateCollector " + _collectorData.ToString() + "", DateTime.Now);
        //    Response<string> res = new();
        //    try
        //    {
        //        if (_collectorData == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Collector details";
        //            return res;
        //        }

        //        CollectorMaster? CM = await _context.CollectorMasters.Where(x => x.CollectorId == _collectorData.collectorId && x.Isdeleted==false && x.IsEnabled==true).Select(x => x).FirstOrDefaultAsync();

        //        //if (String.IsNullOrEmpty(_collectorData.updatedBy))
        //        //    _collectorData.updatedBy = username;

        //        if (CM == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Valid Collector ID";
        //        }
        //        else
        //        {
        //            CM.CollectorName = _collectorData.collectorName;
        //            CM.CollectorIp = _collectorData.collectorIp;
        //            CM.DomainName = _collectorData.domainName;
        //            CM.UserName = _collectorData.userName;
        //            CM.Password = _collectorData.password.Encrypt();
        //            CM.IsEnabled = _collectorData.isEnabled;
        //            CM.UpdatedBy = username;
        //            CM.UpdatedAt = DateTime.Now;
        //            _context.SaveChanges();
        //        }

        //        res.isSuccess = true;
        //        res.code = "Success";
        //        res.message = "Collector Updated Successfully!";

        //        _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime}", "Ended SaveCollector " + res.ToString() + "", DateTime.Now);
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

        //public override async Task<Response<string>> DeleteCollector(int collectorId, string username)
        //{
        //    _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime}", "DeleteCollector ID=" + collectorId + "", DateTime.Now);
        //    Response<string> res = new();
        //    try
        //    {
        //        if (collectorId == 0)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "Please Enter Valid Collector ID";
        //            return res;
        //        }

        //        CollectorMaster? CM = await _context.CollectorMasters.Where(x => x.CollectorId == collectorId).Select(x => x).FirstOrDefaultAsync();

        //        //if (String.IsNullOrEmpty(CM.DeletedBy))
        //        //    CM.DeletedBy = username;

        //        if (CM == null)
        //        {
        //            res.isSuccess = false;
        //            res.code = "Error";
        //            res.message = "This Collector Not Available";
        //            return res;
        //        }
        //        else
        //        {
        //            CM.Isdeleted = true;
        //            CM.IsEnabled = false;
        //            CM.DeletedBy = username;
        //            CM.DeletedAt = DateTime.Now;
        //            _context.SaveChanges();
        //        }

        //        res.isSuccess = true;
        //        res.code = "Success";
        //        res.message = "Collector Deleted Successfully!";

        //        _logger.LogInformation("Scheduler {BusinessLayerEvent} at {dateTime} " + res.ToString() + "", "DeleteCollector", DateTime.Now);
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

    }
}
