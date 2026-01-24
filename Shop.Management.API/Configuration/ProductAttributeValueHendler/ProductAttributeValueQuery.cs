using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ProductAttributeValue;

namespace Shop.Management.API.Configuration.ProductAttributeValueHendler
{
    public record class SaveProductAttributeValueQuery(ProductAttributeValueDto _productAttributeValueDto, string username) : IRequest<Response<string>>;
    public record class GetAllProductAttributeValueQuery() : IRequest<Response<List<ProductAttributeValueDto>>>;
    public record class GetByIdProductAttributeValueQuery(int Id) : IRequest<Response<ProductAttributeValueDto>>;
    public record class UpdateProductAttributeValueQuery(ProductAttributeValueDto _productAttributeValueDto, string username) : IRequest<Response<string>>;
    public record class DeleteProductAttributeValueQuery(int Id, string username) : IRequest<Response<string>>;
}
