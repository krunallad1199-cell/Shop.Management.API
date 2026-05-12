using System.Collections.Generic;
using System.Threading.Tasks;
using Shop.Management.Entity.Comman_Respons;

namespace Shop.Management.Repository.Audit
{
    public interface IAuditRepository
    {
        Task LogActivity(int userId, string action, string module, int? entityId, string? detail, string? ipAddress);
        Task<Response<List<AuditLogDto>>> GetActivityLogs(int? userId, string? module, int? days);
    }

    public class AuditLogDto
    {
        public long id { get; set; }
        public string userName { get; set; } = null!;
        public string action { get; set; } = null!;
        public string module { get; set; } = null!;
        public int? entityId { get; set; }
        public string? detail { get; set; }
        public string? ipAddress { get; set; }
        public DateTime createdDate { get; set; }
    }
}
