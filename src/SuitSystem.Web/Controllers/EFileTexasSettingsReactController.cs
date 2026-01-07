using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class EFileTexasSettingsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EFileTexasSettingsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetEFileTexasSettingsReact.Request()).Result,
                    "get efiletexas settings"),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToChangeLookupDataFor("change eFiling settings", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateEFileTexasSettingsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update efiletexas settings"));
        }
    }
}