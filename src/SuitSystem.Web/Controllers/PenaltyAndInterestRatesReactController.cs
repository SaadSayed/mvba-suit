using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class PenaltyAndInterestRatesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PenaltyAndInterestRatesReactController(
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
            return AsReactJson(TryCatch(() => _mediator.Send(new ListPenaltyAndInterestRatesReact.Request()).Result,
                    "list Penalty And Interest Rates"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetPenaltyAndInterestRateReact.Request(id)).Result,
                    "get Penalty And Interest Rate " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("edit Penalty And Interest Rate info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdatePenaltyAndInterestRateReact.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "update Penalty And Interest Rate " + requestModel.Id));
        }

        [RequiresAdminPermissionFor("create Penalty And Interest Rates", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreatePenaltyAndInterestRateReact.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "create new Penalty And Interest Rate " + requestModel.Name));
        }
    }
}