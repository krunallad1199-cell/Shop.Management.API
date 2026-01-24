using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ProductAttributeValue;

namespace Shop.Management.API.Configuration.ProductAttributeValueHendler
{
    public class ProductAttributeValueHendler : IRequestHandler<SaveProductAttributeValueQuery, Response<string>>, IRequestHandler<GetAllProductAttributeValueQuery, Response<List<ProductAttributeValueDto>>>, IRequestHandler<GetByIdProductAttributeValueQuery, Response<ProductAttributeValueDto>>,
         IRequestHandler<UpdateProductAttributeValueQuery, Response<string>>, IRequestHandler<DeleteProductAttributeValueQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductAttributeValueHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveProductAttributeValueQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ProductAttributeValue.SaveProductAttributeValue(request._productAttributeValueDto, request.username);
        }

        public async Task<Response<List<ProductAttributeValueDto>>> Handle(GetAllProductAttributeValueQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ProductAttributeValue.GetAllProductAttributeValue();
        }

        public async Task<Response<ProductAttributeValueDto>> Handle(GetByIdProductAttributeValueQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ProductAttributeValue.GetByIdProductAttributeValue(request.Id);
        }

        public async Task<Response<string>> Handle(UpdateProductAttributeValueQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ProductAttributeValue.UpdateProductAttributeValue(request._productAttributeValueDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteProductAttributeValueQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ProductAttributeValue.DeleteProductAttributeValue(request.Id, request.username);
        }

    }
}
