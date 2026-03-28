using MediatR;
using Shop.Management.Entity.Category;
using Shop.Management.Entity.Comman_Respons;

namespace Shop.Management.API.Configuration.CategoryHendler
{
    public class CategoryHendler : IRequestHandler<SaveCategoryQuery, Response<string>>,
            IRequestHandler<GetAllActiveCategoriesQuery,Response<List<CategoryDto>>>,
            IRequestHandler<GetCategoryByIdQuery,Response<CategoryDto>>,
            IRequestHandler<GetCategoryByShopTypeIdQuery, Response<List<CategoryDto>>>,
            IRequestHandler<DeleteCategoryQuery,Response<string>>,
            IRequestHandler<UpdateCategoryQuery,Response<string>>,
            IRequestHandler<DeleteMultipleCategoriesQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryHendler(IUnitOfWork unitOfWork)
        { 
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Category.SaveCategory(request.CategoryData, request.Username);
        }

        public async Task<Response<List<CategoryDto>>> Handle(GetAllActiveCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Category.GetAllActiveCategories();
        }

        public async Task<Response<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Category.GetCategoryById(request.CategoryId);
        }

        public async Task<Response<List<CategoryDto>>> Handle(GetCategoryByShopTypeIdQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Category.GetCategoryByShopTypeId(request.ShopTypeId);
        }

        public async Task<Response<string>> Handle(UpdateCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Category.UpdateCategory(request.CategoryData, request.Username);
        }

        public async Task<Response<string>> Handle(DeleteCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Category.DeleteCategory(request.CategoryId, request.Username);
        }

        public async Task<Response<string>> Handle(DeleteMultipleCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Category.DeleteMultipleCategories(request.Ids, request.Username);
        }

    }
}
