using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class JurisdictionLetterDefaultsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public JurisdictionLetterDefaultsController(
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
            return AsReactJson(TryCatch(() => _mediator.Send(new ListJurisdictionLetterDefaults.Request()).Result,
                    "list all jurisdiction letter defaults"),
                JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetForJurisdiction(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetJurisdictionLetterDefaultsForJurisdiction.Request(id)).Result,
                    "list jurisdiction letter defaults for jurisdiction "+id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToRequestMassMailFor("Create Jurisdiction letter defaults")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateJurisdictionLetterDefault.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create jurisdiction letter default"));
        }

        [RequiresPermissionToRequestMassMailFor("Delete Jurisdiction letter defaults")]
        [AcceptVerbs(HttpVerbs.Delete)]
        public JsonResult Delete(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new DeleteJurisdictionLetterDefault.Request(id)).Result,
                "delete jurisdiction letter default "+id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetJurisdictionLetterDefault.Request(id)).Result,
                    "get jurisdiction letter default "+id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToRequestMassMailFor("Update Jurisdiction letter defaults")]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateJurisdictionLetterDefault.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction letter default "+request.Id));
        }
    }
}