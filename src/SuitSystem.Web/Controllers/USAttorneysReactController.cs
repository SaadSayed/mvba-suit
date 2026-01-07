using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class USAttorneysReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public USAttorneysReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }


        [RequiresPermissionToChangeLookupDataFor("delete U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleUSAttorneysByIdReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple U.S. attorneys"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetUSAttorneyReact.Request(id)).Result,
                    "load edit U.S. attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListUSAttorneysReact.Request()).Result,
                    "list U.S. attorneys"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleUSAttorneyAddressLabelsInOneFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "generate address labels for multiple U.S. attorneys in one file");
        }

        [RequiresPermissionToChangeLookupDataFor("save U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateUSAttorneyReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new U.S. attorney"));
        }

        [RequiresPermissionToChangeLookupDataFor("update U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateUSAttorneyReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update U.S. attorney " + request.Id));
        }
    }
}