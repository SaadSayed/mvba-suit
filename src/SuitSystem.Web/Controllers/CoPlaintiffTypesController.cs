using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CoPlaintiffTypesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CoPlaintiffTypesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete Co-Plaintiff Type", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteCoPlaintiffTypeByIdAngular.Request(id)).Result,
                "delete Co-Plaintiff type " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("delete Co-Plaintiff Types", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteMultiple(DeleteMultipleCoPlaintiffTypesByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple Co-Plaintiff types "));
        }

        [RequiresPermissionToChangeLookupDataFor("edit Co-Plaintiff Type", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetCoPlaintiffTypeAngular.Request(id)).Result,
                    "edit Co-Plaintiff type " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("list Co-Plaintiff types", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListCoPlaintiffTypesAngular.Request()).Result,
                    "list Co-Plaintiff types"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("add new Co-Plaintiff Type", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupCoPlaintiffTypeAngularModel.Request()).Result,
                    "add new Co-Plaintiff type "),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("create Co-Plaintiff Type", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateCoPlaintiffTypeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "create Co-Plaintiff type: " + request.Name));
        }

        [RequiresPermissionToChangeLookupDataFor("update Co-Plaintiff Type", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateCoPlaintiffTypeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update Co-Plaintiff type " + request.Id + " to " + request.Name));
        }
    }
}