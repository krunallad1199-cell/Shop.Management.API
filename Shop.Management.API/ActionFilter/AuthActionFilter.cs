//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using SyncWare.AIMS.Entities.Channel;
//using SyncWare.AIMS.Entities.Common;
//using SyncWare.AIMS.Repository.Service;

//namespace SyncWare.AIMS.API.ActionFilter
//{
//    public class AuthActionFilter : Attribute, IAsyncActionFilter
//    {
//        public string? Module { get; set; }
//        public UserPermissionType PermissionType { get; set; }

//        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
//        {
//            var userClaims = context.HttpContext.User.Claims.ToList();

//            Response<ChannelData> res = new();

//            if (userClaims == null)
//            {
//                res.isSuccess = false;
//                res.code = "Error";
//                res.message = "Please Check your Login details";

//                context.Result = new BadRequestObjectResult(res);
//                return;
//            }

//            var roleId = userClaims?.FirstOrDefault(x => x.Type.Equals("RoleId", StringComparison.OrdinalIgnoreCase))?.Value;

//            PermissionServiceFilter permissionService = (PermissionServiceFilter)context.HttpContext.RequestServices.GetService(typeof(PermissionServiceFilter));

//            var userPermission = permissionService.GetPermission();
            
//            var permission = userPermission.Where(x => x.UserRoleId == Convert.ToByte(roleId) && x.PermissionName == Module).Select(x => x).FirstOrDefault();
//            if (permission == null)
//            {
//                res.isSuccess = false;
//                res.message = "UnAuthorized";
//                res.code = "401";
//                context.Result = new UnauthorizedObjectResult(res);
//                return;
//            }

//            switch (PermissionType)
//            {
//                case UserPermissionType.AllowView:
//                    if (!permission.AllowView)
//                    {
//                        context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
//                        return;
//                    }
//                    break;
//                case UserPermissionType.AllowInsert:
//                    if (!permission.AllowInsert)
//                    {
//                        context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
//                        return;
//                    }
//                    break;
//                case UserPermissionType.AllowUpdate:
//                    if (!permission.AllowUpdate)
//                    {
//                        context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
//                        return;
//                    }
//                    break;
//                case UserPermissionType.AllowDelete:
//                    if (!permission.AllowDelete)
//                    {
//                        context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
//                        return;
//                    }
//                    break;

//                default:
//                    context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
//                    return;
//            }

//            var result = await next();
//        }
//    }

//}
