using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Management.Repository.Audit
{
    public class Audit : IAuditRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public Audit(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogActivity(int userId, string action, string module, int? entityId, string? detail, string? ipAddress)
        {
            try
            {
                var log = new AuditLog
                {
                    UserId = userId,
                    Action = action,
                    Module = module,
                    EntityId = entityId,
                    Detail = detail,
                    IpAddress = ipAddress,
                    CreatedDate = DateTime.Now
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Audit Log Error: {ex.Message}");
            }
        }

        public async Task<Response<List<AuditLogDto>>> GetActivityLogs(int? userId, string? module, int? days)
        {
            try
            {
                var query = _context.AuditLogs.Include(a => a.User).AsQueryable();

                if (userId.HasValue)
                    query = query.Where(a => a.UserId == userId.Value || a.User.ParentUserId == userId.Value);

                if (!string.IsNullOrEmpty(module))
                    query = query.Where(a => a.Module == module);

                if (days.HasValue)
                {
                    var dateLimit = DateTime.Now.AddDays(-days.Value);
                    query = query.Where(a => a.CreatedDate >= dateLimit);
                }

                var logs = await query
                    .OrderByDescending(a => a.CreatedDate)
                    .Take(500)
                    .Select(a => new AuditLogDto
                    {
                        id = a.Id,
                        userName = a.User.FullName ?? a.User.Email,
                        action = a.Action,
                        module = a.Module,
                        entityId = a.EntityId,
                        detail = a.Detail,
                        ipAddress = a.IpAddress,
                        createdDate = a.CreatedDate
                    }).ToListAsync();

                return new Response<List<AuditLogDto>> { isSuccess = true, code = "Success", data = logs };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new Response<List<AuditLogDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }
    }
}
