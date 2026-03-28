using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.UnitType;

namespace Shop.Management.Repository.UnitType
{
    public interface IUnitTypeRepository<T> where T : class
    {
        Task<Response<string>> SaveUnitType(UnitTypeDto _unitTypeDto, string username);
        Task<Response<List<UnitTypeDto>>> GetAllUnitType();
        Task<Response<UnitTypeDto>> GetByIdUnitType(int Id);
        Task<Response<string>> UpdateUnitType(UnitTypeDto _unitTypeDto, string username);
        Task<Response<string>> DeleteUnitType(int Id, string username);
        Task<Response<string>> DeleteMultipleUnitTypes(List<int> ids, string username);
    }
}
