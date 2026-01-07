using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class OfficesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public OfficesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresAdminPermissionFor("edit Office info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetOfficeAngular.Request(id)).Result,
                    "edit Office " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListOfficesAngular.Request()).Result,
                    "list active Offices"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("edit Office info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateOfficeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update Office " + request.Id));
        }

        [DoesNotWriteToSqlServer]
        [RequiresAdminPermissionFor("add new Offices", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupOfficeAngular.Request()).Result,
                    "load create-new Office page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("create Offices", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateOfficeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new Office " + request.Name));
        }
    }
}