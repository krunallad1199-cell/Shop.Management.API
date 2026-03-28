using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Product;


namespace Shop.Management.API.Configuration.ProductHendler
{
        public class ProductHendler : IRequestHandler<SaveProductQuery, Response<string>>, IRequestHandler<GetAllProductsQuery, Response<List<ProductDto>>>, IRequestHandler<GetByIdProductQuery, Response<ProductDto>>,
         IRequestHandler<UpdateProductQuery, Response<string>>, IRequestHandler<DeleteProductQuery, Response<string>>,
         IRequestHandler<DeleteMultipleProductsQuery, Response<string>>
        {
            private readonly IUnitOfWork _unitOfWork;

            public ProductHendler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<Response<string>> Handle(SaveProductQuery request, CancellationToken cancellationToken)
            {
                return await _unitOfWork.Product.SaveProduct(request._productDto, request.username);
            }

            public async Task<Response<List<ProductDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
            {
                return await _unitOfWork.Product.GetAllActiveProducts();
            }

            public async Task<Response<ProductDto>> Handle(GetByIdProductQuery request, CancellationToken cancellationToken)
            {
                return await _unitOfWork.Product.GetProductById(request.Id);
            }

            public async Task<Response<string>> Handle(UpdateProductQuery request, CancellationToken cancellationToken)
            {
                return await _unitOfWork.Product.UpdateProduct(request._productDto, request.username);
            }

            public async Task<Response<string>> Handle(DeleteProductQuery request, CancellationToken cancellationToken)
            {
                return await _unitOfWork.Product.DeleteProduct(request.Id, request.username);
            }

            public async Task<Response<string>> Handle(DeleteMultipleProductsQuery request, CancellationToken cancellationToken)
            {
                return await _unitOfWork.Product.DeleteMultipleProducts(request.Ids, request.username);
            }

        }
    
}
