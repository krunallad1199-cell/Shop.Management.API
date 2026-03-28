using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.UnitType;

namespace Shop.Management.API.Configuration.UnitTypeHendler
{
    public record class SaveUnitTypeQuery(UnitTypeDto _unitTypeDto, string username) : IRequest<Response<string>>;
    public record class GetAllUnitTypeQuery() : IRequest<Response<List<UnitTypeDto>>>;
    public record class GetByIdUnitTypeQuery(int Id) : IRequest<Response<UnitTypeDto>>;
    public record class UpdateUnitTypeQuery(UnitTypeDto _unitTypeDto, string username) : IRequest<Response<string>>;
    public record class DeleteUnitTypeQuery(int Id, string username) : IRequest<Response<string>>;
    public record class DeleteMultipleUnitTypesQuery(List<int> Ids, string username) : IRequest<Response<string>>;
}
