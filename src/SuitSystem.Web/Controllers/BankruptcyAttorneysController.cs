using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyAttorneysController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyAttorneysController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change attorney information", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ConvertUncertainAttorneyToParticipant(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ConvertUncertainAttorneyToParticipantAngular.Request(id)).Result,
                "convert uncertain bankruptcy attorney " + id + " to participant"));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("delete attorney", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteBankruptcyAttorneyByIdAngular.Request(id)).Result,
                "delete bankruptcy attorney " + id));
        }

        [DoesNotWriteToSqlServer]
        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("edit attorneys", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBankruptcyAttorneyAngular.Request(id)).Result,
                    "edit bankruptcy attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change attorney information", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MarkUncertainAttorneyAsValid(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new MarkUncertainAttorneyAsValidAngular.Request(id)).Result,
                "mark uncertain bankruptcy attorney " + id + " as valid"));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add attorneys", Order = 20)]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupBankruptcyAttorneyAngular.Request(id)).Result,
                    "load create new bankruptcy attorney page for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult GetCommonBankruptcyAttorney(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetCommonBankruptcyAttorneyAngular.Request(id)).Result,
                    "populate bankruptcy attorney from common attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulateBankruptcyAttorney(PopulateBankruptcyAttorneyFromCommonBankruptcyAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "populate bankruptcy attorney from common attorney " + request.CommonAttorneyId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change bankruptcy attorney information", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateBankruptcyAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new bankruptcy attorney on bankruptcy case " + request.BankruptcyCaseId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change attorney information", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateBankruptcyAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy attorney " + request.Id));
        }
    }
}