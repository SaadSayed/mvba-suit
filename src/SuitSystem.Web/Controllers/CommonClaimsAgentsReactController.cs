using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class CommonClaimsAgentsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonClaimsAgentsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("mark common claims agents inactive", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(MarkMultipleCommonClaimsAgentsAsInactiveByIdReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "mark one or more common claims agents as inactive"));
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetCommonClaimsAgentReact.Request(id)).Result,
                    "edit common claims agent " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListCommonClaimsAgentsReact.Request()).Result,
                    "list common claims agents"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleCommonClaimsAgentAddressLabelsInOneFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "print labels for multiple common claims agents in one file");
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("create a common claims agent", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateCommonClaimsAgentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create a common claims agent"));
        }
        
        [RequiresPermissionToChangeBankruptcyLookupDataFor("update common claims agent", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateCommonClaimsAgentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update common claims agent " + request.Id));
        }
    }
}