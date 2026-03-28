using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.API.Configuration.ShopHendler
{
    public record class SaveShopQuery(ShopDto _shopDto, string username) : IRequest<Response<string>>;
    public record class GetAllShopQuery() : IRequest<Response<List<ShopDto>>>;
    public record class GetByIdShopQuery(int Id) : IRequest<Response<ShopDto>>;
    public record class UpdateShopQuery(ShopDto _shopDto, string username) : IRequest<Response<string>>;
    public record class DeleteShopQuery(int Id, string username) : IRequest<Response<string>>;
    public record class DeleteMultipleShopsQuery(List<int> Ids, string username) : IRequest<Response<string>>;
}
