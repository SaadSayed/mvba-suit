using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class ClerksController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ClerksController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete clerks", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleClerksById.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple clerks"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetClerk.Request(id)).Result,
                    "edit clerk " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListClerks.Request()).Result,
                    "list clerks"),
                JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleClerkAddressLabelsInOneFile.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "print labels for multiple clerks in one file");
        }

        [RequiresPermissionToChangeLookupDataFor("create a clerk", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateClerk.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create a clerk "));
        }

        [RequiresPermissionToChangeLookupDataFor("update clerk", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateClerk.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update clerk " + request.Id));
        }
    }
}