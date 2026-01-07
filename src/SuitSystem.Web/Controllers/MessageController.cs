using System.Diagnostics;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class MessageController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public MessageController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        public JsonResult Handle(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new ProcessMessage.Request(id)).Result.Alert,
                    "process message " + id),
                JsonRequestBehavior.AllowGet);
        }
    }
}