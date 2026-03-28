using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.SubProductCategory;

namespace Shop.Management.API.Configuration.SubProductCategoryHendler
{
    public record class SaveSubProductCategoryQuery(SubProductCategoryDto _subProductCategoryDto, string username) : IRequest<Response<string>>;
    public record class GetAllSubProductCategoryQuery() : IRequest<Response<List<SubProductCategoryDto>>>;
    public record class GetByIdSubProductCategoryQuery(int Id) : IRequest<Response<SubProductCategoryDto>>;
    public record class GetSubProductCategoryByCategoryIdQuery(int CategoryId) : IRequest<Response<List<SubProductCategoryDto>>>;
    public record class UpdateSubProductCategoryQuery(SubProductCategoryDto _subProductCategoryDto, string username) : IRequest<Response<string>>;
    public record class DeleteSubProductCategoryQuery(int Id, string username) : IRequest<Response<string>>;
}
