using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommonServicePartiesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonServicePartiesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete common service party info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteCommonServicePartyByIdAngular.Request(id)).Result,
                "delete common service party " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("delete common service parties", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteMultiple(DeleteMultipleCommonServicePartiesByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common service parties"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateAddressLabel.SessionKey, "Address Label")).Result,
                "download address label");
        }

        [RequiresPermissionToChangeLookupDataFor("edit common service party info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetCommonServicePartyAngular.Request(id)).Result,
                    "edit common service party " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("list common service parties", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListCommonServicePartiesAngular.Request()).Result,
                    "list common service parties"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ConvertToCommonServicePartyAngularModel.Request()).Result,
                    "load new common service party page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabel(GenerateCommonServicePartyAddressLabelAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate address label for common service party " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabels(GenerateMultipleCommonServicePartyAddressLabelsInOneFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate address labels for multiple common service parties in one file"));
        }

        [RequiresPermissionToChangeLookupDataFor("save common service party info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateCommonServicePartyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new common service party"));
        }

        [RequiresPermissionToChangeLookupDataFor("update common service party info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateCommonServicePartyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update common service party " + request.Id));
        }
    }
}