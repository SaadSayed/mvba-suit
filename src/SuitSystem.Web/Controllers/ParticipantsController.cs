using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class ParticipantsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ParticipantsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("delete participant", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteBankruptcyParticipantByIdAngular.Request(id)).Result,
                "delete participant " + id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("edit participants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBankruptcyParticipantAngular.Request(id)).Result,
                    "edit participant " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add participants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id, string referrerId)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupBankruptcyParticipantAngular.Request(id, referrerId)).Result,
                    "create new participant for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("save participant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateBankruptcyParticipantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save participant for bankruptcy case " + request.BankruptcyCaseId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change participant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateBankruptcyParticipantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy case participant " + request.Id));
        }
    }
}