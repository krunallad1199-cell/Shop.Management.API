using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.UnitType;

namespace Shop.Management.API.Configuration.UnitTypeHendler
{
    public class SupplierHendler : IRequestHandler<SaveUnitTypeQuery, Response<string>>, IRequestHandler<GetAllUnitTypeQuery, Response<List<UnitTypeDto>>>, IRequestHandler<GetByIdUnitTypeQuery, Response<UnitTypeDto>>,
         IRequestHandler<UpdateUnitTypeQuery, Response<string>>, IRequestHandler<DeleteUnitTypeQuery, Response<string>>,
         IRequestHandler<DeleteMultipleUnitTypesQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveUnitTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.UnitType.SaveUnitType(request._unitTypeDto, request.username);
        }

        public async Task<Response<List<UnitTypeDto>>> Handle(GetAllUnitTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.UnitType.GetAllUnitType();
        }

        public async Task<Response<UnitTypeDto>> Handle(GetByIdUnitTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.UnitType.GetByIdUnitType(request.Id);
        }

        public async Task<Response<string>> Handle(UpdateUnitTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.UnitType.UpdateUnitType(request._unitTypeDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteUnitTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.UnitType.DeleteUnitType(request.Id, request.username);
        }

        public async Task<Response<string>> Handle(DeleteMultipleUnitTypesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.UnitType.DeleteMultipleUnitTypes(request.Ids, request.username);
        }

    }
}
