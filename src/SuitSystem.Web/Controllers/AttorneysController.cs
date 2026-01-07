using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class AttorneysController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AttorneysController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresAdminPermissionFor("edit attorney", Order = 20)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetAttorneyAngular.Request(id)).Result,
                    "edit attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListAttorneysAngular.Request()).Result,
                    "list attorneys"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("update attorney", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update attorney " + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("update attorney", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MakeSigningAttorneyForAllBankruptcies(MakeSigningAttorneyForAllBankruptciesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "make attorney " + request.Id + " the signing attorney for all bankruptcies."));
        }
    }
}