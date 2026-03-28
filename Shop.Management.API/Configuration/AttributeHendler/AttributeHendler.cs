using MediatR;
using Shop.Management.Entity.Attribute;
using Shop.Management.Entity.Comman_Respons;




namespace Shop.Management.API.Configuration.AttributeHendler
{
    public class AttributeHendler : IRequestHandler<SaveAttributeQuery, Response<string>>, IRequestHandler<GetAllAttributeQuery, Response<List<AttributeDto>>>, IRequestHandler<GetByIdAttributeQuery, Response<AttributeDto>>,
          IRequestHandler<UpdateAttributeQuery, Response<string>>, IRequestHandler<DeleteAttributeQuery, Response<string>>,
          IRequestHandler<DeleteMultipleAttributesQuery, Response<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttributeHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Attribute.SaveAttribute(request._attributeDto, request.username);
        }

        public async Task<Response<List<AttributeDto>>> Handle(GetAllAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Attribute.GetAllAttribute();
        }

        public async Task<Response<AttributeDto>> Handle(GetByIdAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Attribute.GetByIdAttribute(request.Id);
        }

        public async Task<Response<string>> Handle(UpdateAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Attribute.UpdateAttribute(request._attributeDto, request.username);
        }

        public async Task<Response<string>> Handle(DeleteAttributeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Attribute.DeleteAttribute(request.Id, request.username);
        }

        public async Task<Response<string>> Handle(DeleteMultipleAttributesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Attribute.DeleteMultipleAttributes(request.Ids, request.username);
        }

    }
}
