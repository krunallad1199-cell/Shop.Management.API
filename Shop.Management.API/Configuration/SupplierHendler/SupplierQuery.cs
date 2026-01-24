using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Supplier;

namespace Shop.Management.API.Configuration.SupplierHendler
{
    public record class SaveSupplierQuery(SupplierDto _supplierDto, string username) : IRequest<Response<string>>;
    public record class GetAllSupplierQuery() : IRequest<Response<List<SupplierDto>>>;
    public record class GetByIdSupplierQuery(int Id) : IRequest<Response<SupplierDto>>;
    public record class UpdateSupplierQuery(SupplierDto _supplierDto, string username) : IRequest<Response<string>>;
    public record class DeleteSupplierQuery(int Id, string username) : IRequest<Response<string>>;
}
