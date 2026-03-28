using MediatR;
using Shop.Management.Entity.Category;
using Shop.Management.Entity.Comman_Respons;



namespace Shop.Management.API.Configuration.CategoryHendler
{
    public record class SaveCategoryQuery(CategoryDto CategoryData, string Username) : IRequest<Response<string>>;

    public record class GetAllActiveCategoriesQuery() : IRequest<Response<List<CategoryDto>>>;

    public record class GetCategoryByIdQuery(int CategoryId) : IRequest<Response<CategoryDto>>;
    
    public record class GetCategoryByShopTypeIdQuery(int ShopTypeId) : IRequest<Response<List<CategoryDto>>>;

    public record class UpdateCategoryQuery(CategoryDto CategoryData, string Username) : IRequest<Response<string>>;

    public record class DeleteCategoryQuery(int CategoryId, string Username) : IRequest<Response<string>>;
    public record class DeleteMultipleCategoriesQuery(List<int> Ids, string Username) : IRequest<Response<string>>;


}
