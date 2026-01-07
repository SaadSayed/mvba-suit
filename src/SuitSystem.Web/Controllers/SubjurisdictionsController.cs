using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SubjurisdictionsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SubjurisdictionsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermissionToChangeLookupDataFor("edit Jurisdiction", Order = 20)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSubjurisdictionAngular.Request(id)).Result,
                    "edit subjurisdiction " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("update Jurisdiction", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSubjurisdictionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteCollectionFee(DeleteSubjurisdictionCollectionFeeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete subjurisdiction collection fee " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddCollectionFee(AddSubjurisdictionCollectionFeeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add collection fee to subjurisdiction " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSubjurisdictionAngular.Request(id)).Result,
                    "create new subjurisdiction for jurisdiction " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("save new subjurisdiction", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateSubjurisdictionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new subjurisdiction " + request.ContractSortName));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListSubjurisdictionsAngular.Request(id)).Result, "show subjurisdictions to order " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(SortSubjurisdictionsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort subjurisdictions for jurisdiction " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateSubjurisdictionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "deactivate subjurisdiction " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Reactivate(ReactivateSubjurisdictionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "reactivate subjurisdiction " + request.Id));
        }
    }
}