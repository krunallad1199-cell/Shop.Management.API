using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Attribute;

namespace Shop.Management.Repository.Attribute
{
    public class Attribute : AttributeRepository<AttributeDto>, IAttribute
    {
        private readonly ILogger _logger;
        public Attribute(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
    }
}
