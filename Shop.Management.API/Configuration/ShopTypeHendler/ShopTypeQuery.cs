using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopType;

namespace Shop.Management.API.Configuration.ShopTypeHendler
{
    public record class SaveShopTypeQuery(ShopTypeDto _shopTypeDto, string username) : IRequest<Response<string>>;
    public record class GetAllShopTypeQuery() : IRequest<Response<List<ShopTypeDto>>>;
    public record class GetByIdShopTypeQuery(int Id) : IRequest<Response<ShopTypeDto>>;
    public record class UpdateShopTypeQuery(ShopTypeDto _shopTypeDto, string username) : IRequest<Response<string>>;
    public record class DeleteShopTypeQuery(int Id, string username) : IRequest<Response<string>>;
    public record class DeleteMultipleShopTypesQuery(List<int> Ids, string username) : IRequest<Response<string>>;
}
