using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class UserPreferencesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UserPreferencesReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Delete)]
        [DoesNotWriteToSqlServer]
        public JsonResult Delete(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new DeleteUserPreferenceReact.Request(id)).Result,
                "delete user preference "+id));
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetUserPreference.Request(id)).Result,
                    "get user preference "+id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListUserPreferences.Request(id)).Result,
                    "list user preferences for user " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Create(CreateUserPreference.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create new user preference"));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        [DoesNotWriteToSqlServer]
        public JsonResult Update(UpdateUserPreference.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update user preference " + request.Id));
        }

    }
}