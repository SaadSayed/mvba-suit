using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class FirmsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public FirmsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListReferenceFirmsAngular.Request()).Result,
                    "load firms"),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(RavenControlNumber id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetReferenceFirmAngular.Request(id)).Result,
                    "load firm for " + id),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult New(RavenControlNumber id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetReferenceFirmAngular.Request(id)).Result,
                    "load new firm"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateReferenceFirmAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                $"save new firm {request.Name}"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddLocation(CreateReferenceFirmLocationAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                $"save new firm location {request.LocationName}"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateLocation(UpdateReferenceFirmLocationAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                $"update existing firm location {request.LocationName}"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteLocation(DeleteReferenceFirmLocationAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                $"delete existing firm location {request.ControlNumber}"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateReferenceFirmAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update firm " + request.Name));
        }
    }
}