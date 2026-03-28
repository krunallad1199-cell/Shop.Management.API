using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.API.Configuration.ShopHendler
{
    public class ShopHendler : IRequestHandler<SaveShopQuery, Response<string>>, IRequestHandler<GetAllShopQuery, Response<List<ShopDto>>>, IRequestHandler<GetByIdShopQuery, Response<ShopDto>>,
         IRequestHandler<UpdateShopQuery, Response<string>>, IRequestHandler<DeleteShopQuery, Response<string>>, IRequestHandler<DeleteMultipleShopsQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShopHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveShopQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Shop.SaveShop(request._shopDto, request.username);
        }

        public async Task<Response<List<ShopDto>>> Handle(GetAllShopQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Shop.GetAllShop();
        }

        public async Task<Response<ShopDto>> Handle(GetByIdShopQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Shop.GetShopById(request.Id);
        }

        public async Task<Response<string>> Handle(UpdateShopQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Shop.UpdateShop(request._shopDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteShopQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Shop.DeleteShop(request.Id, request.username);
        }

        public async Task<Response<string>> Handle(DeleteMultipleShopsQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Shop.DeleteMultipleShops(request.Ids, request.username);
        }

    }
}
