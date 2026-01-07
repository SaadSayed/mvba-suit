using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class MassMailController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MassMailController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadMassMail.Request()).Result,
                "download mass mailing report");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(GenerateMassMail.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "generate mass mailing files"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateSample(GenerateMassMailSampleFile.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "generate mass mailing sample file"));
        }
    }
}