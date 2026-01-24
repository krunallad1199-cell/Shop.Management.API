using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Supplier;

namespace Shop.Management.API.Configuration.SupplierHendler
{
    public class SupplierHendler : IRequestHandler<SaveSupplierQuery, Response<string>>, IRequestHandler<GetAllSupplierQuery, Response<List<SupplierDto>>>, IRequestHandler<GetByIdSupplierQuery, Response<SupplierDto>>,
         IRequestHandler<UpdateSupplierQuery, Response<string>>, IRequestHandler<DeleteSupplierQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveSupplierQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Supplier.SaveSupplier(request._supplierDto, request.username);
        }

        public async Task<Response<List<SupplierDto>>> Handle(GetAllSupplierQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Supplier.GetAllSupplier();
        }

        public async Task<Response<SupplierDto>> Handle(GetByIdSupplierQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Supplier.GetSupplierById(request.Id);
        }

        public async Task<Response<string>> Handle(UpdateSupplierQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Supplier.UpdateSupplier(request._supplierDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteSupplierQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Supplier.DeleteSupplier(request.Id, request.username);
        }

    }
}
