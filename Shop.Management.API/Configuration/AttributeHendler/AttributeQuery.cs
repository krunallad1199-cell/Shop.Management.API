using MediatR;
using Shop.Management.Entity.Attribute;
using Shop.Management.Entity.Comman_Respons;


namespace Shop.Management.API.Configuration.AttributeHendler
{
    
        public record class SaveAttributeQuery(AttributeDto _attributeDto, string username) : IRequest<Response<string>>;
        public record class GetAllAttributeQuery() : IRequest<Response<List<AttributeDto>>>;
        public record class GetByIdAttributeQuery(int Id) : IRequest<Response<AttributeDto>>;
        public record class UpdateAttributeQuery(AttributeDto _attributeDto, string username) : IRequest<Response<string>>;
        public record class DeleteAttributeQuery(int Id, string username) : IRequest<Response<string>>;
        public record class DeleteMultipleAttributesQuery(List<int> Ids, string username) : IRequest<Response<string>>;
    
}
