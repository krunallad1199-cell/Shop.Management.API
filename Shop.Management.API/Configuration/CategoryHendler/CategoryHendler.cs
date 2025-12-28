using MediatR;

namespace Shop.Management.API.Configuration.CategoryHendler
{
    public class AuthHandler //: IRequestHandler<LoginQuery, Response<JWTModel>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
    }
}
