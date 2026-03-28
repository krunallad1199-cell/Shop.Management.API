using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Attribute;
using Shop.Management.Entity.Comman_Respons;

namespace Shop.Management.Repository.Attribute
{
    public class AttributeRepository<T> : IAttributeRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public AttributeRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public virtual Task<Response<string>> SaveAttribute(AttributeDto _attributeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<AttributeDto>>> GetAllAttribute()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<AttributeDto>> GetByIdAttribute(int Id1)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateAttribute(AttributeDto _attributeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteAttribute(int attributeId, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteMultipleAttributes(List<int> ids, string username)
        {
            throw new NotImplementedException();
        }
    }
}
