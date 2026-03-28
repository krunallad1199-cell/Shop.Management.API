using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopType;

namespace Shop.Management.API.Configuration.ShopTypeHendler
{
    public class ShopTypeHendler : IRequestHandler<SaveShopTypeQuery, Response<string>>,
          IRequestHandler<GetAllShopTypeQuery, Response<List<ShopTypeDto>>>, IRequestHandler<GetByIdShopTypeQuery, Response<ShopTypeDto>>,
          IRequestHandler<UpdateShopTypeQuery, Response<string>>, IRequestHandler<DeleteShopTypeQuery, Response<string>>,
          IRequestHandler<DeleteMultipleShopTypesQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShopTypeHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveShopTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopType.SaveShopType(request._shopTypeDto, request.username);
        }

        public async Task<Response<List<ShopTypeDto>>> Handle(GetAllShopTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopType.GetAllShopType();
        }

        public async Task<Response<ShopTypeDto>> Handle(GetByIdShopTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopType.GetShopTypeById(request.Id);
        }

        public async Task<Response<string>> Handle(UpdateShopTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopType.UpdateShopType(request._shopTypeDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteShopTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopType.DeleteShopType(request.Id, request.username);
        }

        public async Task<Response<string>> Handle(DeleteMultipleShopTypesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.ShopType.DeleteMultipleShopTypes(request.Ids, request.username);
        }

    }
}
