using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;
using Shop.Management.Entity.ShopTypeAttribute;

namespace Shop.Management.API.Configuration.ShopHendler
{
    public record class SaveShopTypeAttributeQuery(ShopTypeAttributeDto _shopTypeAttributeDto, string username) : IRequest<Response<string>>;
    public record class GetAllShopTypeAttributeQuery() : IRequest<Response<List<ShopTypeAttributeDto>>>;
    public record class GetShopTypeAttributeByIdQuery(int Id) : IRequest<Response<ShopTypeAttributeDto>>;
    public record class UpdateShopTypeAttributeQuery(ShopTypeAttributeDto _shopTypeAttributeDto, string username) : IRequest<Response<string>>;
    public record class DeleteShopTypeAttributeQuery(int Id, string username) : IRequest<Response<string>>;
}
