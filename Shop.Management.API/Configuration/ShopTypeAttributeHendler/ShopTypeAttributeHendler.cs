using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopTypeAttribute;

namespace Shop.Management.API.Configuration.ShopTypeAttributeHendler
{
    public class ShopTypeAttributeHendler : IRequestHandler<SaveShopTypeAttributeQuery, Response<string>>, IRequestHandler<GetAllShopTypeAttributeQuery, Response<List<ShopTypeAttributeDto>>>, IRequestHandler<GetShopTypeAttributeByIdQuery, Response<List<ShopTypeAttributeDto>>>,
         IRequestHandler<UpdateShopTypeAttributeQuery, Response<string>>, IRequestHandler<DeleteShopTypeAttributeQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShopTypeAttributeHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveShopTypeAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopTypeAttribute.SaveShopTypeAttribute(request._shopTypeAttributeDto, request.username);
        }

        public async Task<Response<List<ShopTypeAttributeDto>>> Handle(GetAllShopTypeAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopTypeAttribute.GetAllShopTypeAttribute();
        }

        public async Task<Response<List<ShopTypeAttributeDto>>> Handle(GetShopTypeAttributeByIdQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopTypeAttribute.GetByIdShopTypeAttribute(request.Id);
        }

        public async Task<Response<string>> Handle(UpdateShopTypeAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopTypeAttribute.UpdateShopTypeAttribute(request._shopTypeAttributeDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteShopTypeAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopTypeAttribute.DeleteShopTypeAttribute(request.Id, request.username);
        }

    }
}
