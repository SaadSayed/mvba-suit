using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommentsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommentsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Delete)]
        public JsonResult Delete(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new MarkDomainEntityCommentAsDeleted.Request(id)).Result,
                "mark domain entity comment "+id+" as deleted"));
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetDomainEntityComment.Request(id)).Result,
                    "get domain entity comment "+id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListDomainEntityComments.Request(id)).Result,
                    "list comments for domain entity " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateDomainEntityComment.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create new domain entity comment"));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateDomainEntityComment.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update domain entity comment " + request.Id));
        }

    }
}