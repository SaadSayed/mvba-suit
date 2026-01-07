using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class UsersReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UsersReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetUserReact.Request(id)).Result,
                    "get user " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListActive()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListUsersReact.Request(false)).Result,
                    "list active users"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ClearEFileTexasUserCodeCache()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ClearEFileTexasUserCodeCacheReact.Request()).Result,
                    "clear efiletexas users code files"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("edit user info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateUserReact.Request userModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(userModel).Result,
                "update user " + userModel.Id));
        }

        [RequiresAdminPermissionFor("clone user info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Clone(CloneUserReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "clone user " + request.OriginalLoginName + " into " + request.LoginName));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListUsersReact.Request(true)).Result,
                "list all users"));
        }

        [RequiresAdminPermissionFor("create users", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateUserReact.Request userModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(userModel).Result,
                "crate new user " + userModel.LoginName));
        }

        [RequiresPermissionToImpersonatePermissions("impersonate permissions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ChangeUserImpersonatedPermission(ChangeUserImpersonatedPermissionReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "change user impersonated permission " + request.PermissionName));
        }

        [RequiresPermissionToImpersonatePermissions("impersonate permissions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ResetUserImpersonatedPermissions()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ResetUserImpersonatedPermissionsReact.Request()).Result,
                "reset user impersonated permissions"));
        }

        [RequiresPermissionToImpersonatePermissions("impersonate permissions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveAllUserImpersonatablePermissions()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new RemoveAllUserImpersonatablePermissionsReact.Request()).Result,
                "remove all user impersonatable permissions"));
        }

    }
}