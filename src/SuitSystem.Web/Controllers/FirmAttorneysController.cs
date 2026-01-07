using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class FirmAttorneysController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public FirmAttorneysController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetReferenceFirmAttorneyAngular.Request(id)).Result,
                    "load firm attorney with bar number " + id),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListReferenceFirmAttorneysAngular.Request()).Result,
                    "load firm attorneys"),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetReferenceFirmAttorneyAngular.Request(id)).Result,
                    "start a new litigation attorney"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateReferenceFirmAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                $"save new firm attorney {request.BarNumber}"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateReferenceFirmAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                $"update an existing firm attorney {request.BarNumber}"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult GetFirmLocation(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListLocationsForFirmAngular.Request(id)).Result,
                    $"get firm locations {id}"),
                JsonRequestBehavior.AllowGet);
        }
    }
}