using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class PenaltyAndInterestRatesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PenaltyAndInterestRatesController(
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
            return AsJson(TryCatch(() => _mediator.Send(new ListPenaltyAndInterestRatesAngular.Request()).Result,
                    "list penaltyAndInterestRates"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("edit penaltyAndInterestRate info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetPenaltyAndInterestRateAngular.Request(id)).Result,
                    "edit penaltyAndInterestRate " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("edit penaltyAndInterestRate info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdatePenaltyAndInterestRateAngular.Request requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "update penaltyAndInterestRate " + requestModel.Id));
        }

        [DoesNotWriteToSqlServer]
        [RequiresAdminPermissionFor("add new penaltyAndInterestRates", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupPenaltyAndInterestRateAngular.Request()).Result,
                    "load create-new penaltyAndInterestRate page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("create penaltyAndInterestRates", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreatePenaltyAndInterestRateAngular.Request requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "save new penaltyAndInterestRate " + requestModel.Name));
        }
    }
}