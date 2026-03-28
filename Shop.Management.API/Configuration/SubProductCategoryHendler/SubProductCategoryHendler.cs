using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.SubProductCategory;

namespace Shop.Management.API.Configuration.SubProductCategoryHendler
{
    public class SubProductCategoryHendler : IRequestHandler<SaveSubProductCategoryQuery, Response<string>>, IRequestHandler<GetAllSubProductCategoryQuery, Response<List<SubProductCategoryDto>>>, IRequestHandler<GetByIdSubProductCategoryQuery, Response<SubProductCategoryDto>>,
         IRequestHandler<GetSubProductCategoryByCategoryIdQuery, Response<List<SubProductCategoryDto>>>,
         IRequestHandler<UpdateSubProductCategoryQuery, Response<string>>, IRequestHandler<DeleteSubProductCategoryQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubProductCategoryHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveSubProductCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.SubProductCategory.SaveSubProductCategory(request._subProductCategoryDto, request.username);
        }

        public async Task<Response<List<SubProductCategoryDto>>> Handle(GetAllSubProductCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.SubProductCategory.GetAllSubProductCategory();
        }

        public async Task<Response<SubProductCategoryDto>> Handle(GetByIdSubProductCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.SubProductCategory.GetByIdSubProductCategory(request.Id);
        }

        public async Task<Response<List<SubProductCategoryDto>>> Handle(GetSubProductCategoryByCategoryIdQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.SubProductCategory.GetSubProductCategoryByCategoryId(request.CategoryId);
        }

        public async Task<Response<string>> Handle(UpdateSubProductCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.SubProductCategory.UpdateSubProductCategory(request._subProductCategoryDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteSubProductCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.SubProductCategory.DeleteSubProductCategory(request.Id, request.username);
        }

    }
}
