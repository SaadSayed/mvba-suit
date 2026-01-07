using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyAttorneysReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyAttorneysReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptcies("change bankruptcy attorney information", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ConvertUncertainAttorneyToParticipant(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ConvertUncertainAttorneyToParticipantReact.Request(id)).Result,
                "convert uncertain bankruptcy attorney " + id + " to participant"));
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy attorneys", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedBankruptcyAttorneysReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy attorneys"));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyAttorneyReact.Request(id)).Result,
                    "edit bankruptcy attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptcies("change attorney information", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MarkUncertainAttorneyAsValid(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new MarkUncertainAttorneyAsValidReact.Request(id)).Result,
                "mark uncertain bankruptcy attorney " + id + " as valid"));
        }

        [RequiresPermissionToChangeBankruptcies("create a new bankruptcy attorney on a bankruptcy case", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateBankruptcyAttorneyReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create a new bankruptcy attorney on a bankruptcy case " + request.BankruptcyCaseId));
        }

        [RequiresPermissionToChangeBankruptcies("update bankruptcy attorney", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyAttorneyReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy attorney " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyAttorneysReact.Request(id)).Result,
                "list attorneys for bankruptcy case " + id), JsonRequestBehavior.AllowGet);
        }
    }
}