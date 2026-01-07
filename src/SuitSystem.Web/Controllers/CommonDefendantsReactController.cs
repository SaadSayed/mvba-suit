using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommonDefendantsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonDefendantsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete common defendants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleCommonDefendantsByIdReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common defendants"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetCommonDefendantReact.Request(id)).Result,
                    "get common defendant " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabels(GenerateMultipleCommonDefendantAddressLabelsInOneFileReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "print labels for multiple common defendants at once"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListCommonDefendantsReact.Request()).Result,
                    "load common defendant list page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("save common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateCommonDefendantReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new common defendant"));
        }

        [RequiresPermissionToChangeLookupDataFor("update common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateCommonDefendantReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update common defendant" + request.Id));
        }
    }
}