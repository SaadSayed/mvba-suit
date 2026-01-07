using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class JurisdictionDefaultsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public JurisdictionDefaultsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetJurisdictionDefaultList.Request()).Result,
                    "list jurisdictions"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetJurisdictionDefault.Request(id)).Result,
                    "get jurisdiction default " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToRequestMassMailFor("Update Jurisdiction defaults")]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateJurisdictionDefault.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction default " + request.Id));
        }
    }
}