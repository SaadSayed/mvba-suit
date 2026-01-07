using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyPacerNameCorrectionsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyPacerNameCorrectionsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("delete bankruptcy pacer name correction info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleBankruptcyPacerNameCorrectionsById.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common bankruptcy pacer name corrections"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyPacerNameCorrectionModel.Request(id)).Result,
                    "edit bankruptcy pacer name correction " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyPacerNameCorrections.Request()).Result,
                    "list bankruptcy pacer name corrections"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("create bankruptcy pacer name correction info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateBankruptcyPacerNameCorrection.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "save bankruptcy pacer name correction " + requestModel.PacerName));
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("update bankruptcy pacer name correction info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyPacerNameCorrection.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save bankruptcy pacer name correction " + request.Id));
        }
    }
}