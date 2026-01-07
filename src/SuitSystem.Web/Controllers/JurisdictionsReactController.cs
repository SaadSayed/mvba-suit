using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class JurisdictionsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public JurisdictionsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetJurisdictionReact.Request(id)).Result,
                    "get jurisdiction " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListJurisdictionsReact.Request()).Result, 
                    "list jurisdictions"), 
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("create Jurisdiction", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateJurisdictionReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create jurisdiction " + request.ContractSortName));
        }

        [RequiresPermissionToChangeLookupDataFor("update Jurisdictions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateJurisdictionReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction " + request.Id));
        }

        [RequiresPermissionToChangeBTotalsBuckets("update Jurisdiction B-Totals Bucket Priorities", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateBTotalsPriorities(UpdateBTotalsPrioritiesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction " + request.Key + " B-Totals bucket priorities"));
        }
    }
}