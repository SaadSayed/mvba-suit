using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class AttorneysReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AttorneysReactController(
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
            return AsReactJson(TryCatch(() => _mediator.Send(new GetAttorneyReact.Request(id)).Result,
                    "get attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListAttorneysReact.Request()).Result,
                    "list attorneys"),
                JsonRequestBehavior.AllowGet);
        }
        
        // [RequiresAdminPermissionFor("update attorney", Order = 20)]
        // [AcceptVerbs(HttpVerbs.Put)]
        // public JsonResult Update(UpdateAttorney.Request request)
        // {
        //     return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
        //         "update attorney " + request.Id));
        // }
        //
        // [RequiresPermissionToChangeLookupDataFor("update attorney", Order = 20)]
        // [AcceptVerbs(HttpVerbs.Put)]
        // public JsonResult MakeSigningAttorneyForAllBankruptcies(MakeSigningAttorneyForAllBankruptcies.Request request)
        // {
        //     return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
        //         "make attorney " + request.Id + " the signing attorney for all bankruptcies."));
        // }
    }
}