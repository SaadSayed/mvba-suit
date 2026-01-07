using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class EFileTexasSettingsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EFileTexasSettingsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetEFileTexasSettingsAngular.Request()).Result,
                    "edit efiletexas settings"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult HasDefaultSettings()
        {
            return Json(_mediator.Send(new GetHasDefaultEFileTexasSettingsAngular.Request()).Result,
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("change eFiling settings", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateEFileTexasSettingsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save efiletexas settings"));
        }
    }
}