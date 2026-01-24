using MediatR;
using Shop.Management.API.Configuration.ShopHendler;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;
using Shop.Management.Entity.ShopTypeAttribute;

namespace Shop.Management.API.Configuration.ShopTypeAttributeHendler
{
//    public class ShopTypeAttributeHendler : IRequestHandler<SaveShopTypeAttributeQuery, Response<string>>, IRequestHandler<GetAllShopTypeAttributeQuery, Response<List<ShopTypeAttributeDto>>>, IRequestHandler<GetShopTypeAttributeByIdQuery, Response<ShopTypeAttributeDto>>,
//         IRequestHandler<UpdateShopTypeAttributeQuery, Response<string>>, IRequestHandler<DeleteShopTypeAttributeQuery, Response<string>>
//    {
//        private readonly IUnitOfWork _unitOfWork;

//        public ShopTypeAttributeHendler(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<Response<string>> Handle(SaveShopTypeAttributeQuery request, CancellationToken cancellationToken)
//        {
//            return await _unitOfWork.ShopType.SaveShop(request._shopDto, request.username);
//        }

//        public async Task<Response<List<ShopDto>>> Handle(GetAllShopTypeAttributeQuery request, CancellationToken cancellationToken)
//        {
//            return await _unitOfWork.Shop.GetAllShop();
//        }

//        public async Task<Response<ShopDto>> Handle(GetShopTypeAttributeByIdQuery request, CancellationToken cancellationToken)
//        {
//            return await _unitOfWork.Shop.GetShopById(request.Id);
//        }

//        public async Task<Response<string>> Handle(UpdateShopTypeAttributeQuery request, CancellationToken cancellationToken)
//        {
//            return await _unitOfWork.Shop.UpdateShop(request._shopDto, request.username);
//        }

//        public async Task<Response<string>> Handle(DeleteShopTypeAttributeQuery request, CancellationToken cancellationToken)
//        {
//            return await _unitOfWork.Shop.DeleteShop(request.Id, request.username);
//        }

//    }
}
