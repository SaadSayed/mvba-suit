using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class UsersController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UsersController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetUserAngular.Request(id)).Result,
                    "edit user " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListUsersAngular.Request(false)).Result,
                    "list active users"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ClearEFileTexasUserCodeCache()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ClearEFileTexasUserCodeCacheAngular.Request()).Result,
                    "clear efiletexas users code files"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("edit user info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateUserAngular.Request userModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(userModel).Result,
                "update user " + userModel.Id));
        }

        [RequiresAdminPermissionFor("clone user info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Clone(CloneUserAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "clone user " + request.OriginalLoginName + " into " + request.LoginName));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ListAll()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListUsersAngular.Request(true)).Result,
                "list all users"));
        }

        [DoesNotWriteToSqlServer]
        [RequiresAdminPermissionFor("add new users", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupUserAngular.Request()).Result,
                    "load create-new user page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("create users", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateUserAngular.Request userModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(userModel).Result,
                "save new user " + userModel.LoginName));
        }

        [RequiresPermissionToImpersonatePermissions("impersonate permissions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ChangeUserImpersonatedPermission(ChangeUserImpersonatedPermissionAngular.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "change user impersonated permission " + request.PermissionName));
        }

        [RequiresPermissionToImpersonatePermissions("impersonate permissions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ResetUserImpersonatedPermissions()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ResetUserImpersonatedPermissionsAngular.Request()).Result,
                "reset user impersonated permissions"));
        }

        [RequiresPermissionToImpersonatePermissions("impersonate permissions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveAllUserImpersonatablePermissions()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new RemoveAllUserImpersonatablePermissionsAngular.Request()).Result,
                "remove all user impersonatable permissions"));
        }

    }
}