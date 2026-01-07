using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class MassMailDefaultsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MassMailDefaultsController(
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
            return AsReactJson(TryCatch(() => _mediator.Send(new GetActiveJurisdictionsForTaxCollectionOrderedByContractSortNameListModel.Request()).Result,
                    "list active jurisdictions"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToRequestMassMailFor("update mass mail defaults", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateMassMailDefault.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update mass mail defaults"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateMassMailDefaultCsv()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GenerateMassMailDefaultsCsvFile.Request()).Result,
                "generate mass mail default csv"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadMassMailDefaultCsv()
        {
            return TryCatch(() => _mediator.Send(new DownloadMassMailDefaultsCsvFile.Request()).Result,
                "download account export");
        }
    }
}