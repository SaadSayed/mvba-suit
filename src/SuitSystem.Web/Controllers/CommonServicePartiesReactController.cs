using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommonServicePartiesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonServicePartiesReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete common service parties", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleCommonServicePartiesByIdReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common service parties"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetCommonServicePartyReact.Request(id)).Result,
                    "get common service party " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListCommonServicePartiesReact.Request()).Result,
                    "list common service parties"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleCommonServicePartyAddressLabelsInOneFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "generate address labels for multiple common service parties in one file");
        }

        [RequiresPermissionToChangeLookupDataFor("save common service party info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateCommonServicePartyReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create new common service party"));
        }

        [RequiresPermissionToChangeLookupDataFor("update common service party info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateCommonServicePartyReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update common service party " + request.Id));
        }
    }
}