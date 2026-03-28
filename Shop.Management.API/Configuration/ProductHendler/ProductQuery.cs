using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Product;

namespace Shop.Management.API.Configuration.ProductHendler
{
    
        public record class SaveProductQuery(ProductDto _productDto, string username) : IRequest<Response<string>>;
        public record class GetAllProductsQuery() : IRequest<Response<List<ProductDto>>>;
        public record class GetByIdProductQuery(int Id) : IRequest<Response<ProductDto>>;
        public record class UpdateProductQuery(ProductDto _productDto, string username) : IRequest<Response<string>>;
        public record class DeleteProductQuery(int Id, string username) : IRequest<Response<string>>;
        public record class DeleteMultipleProductsQuery(List<int> Ids, string username) : IRequest<Response<string>>;
    
}
