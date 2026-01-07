using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CoPlaintiffsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CoPlaintiffsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete Co-Plaintiffs", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleCommonCoPlaintiffsById.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common coplaintiffs"));
        }

        [RequiresPermissionToChangeLookupDataFor("edit Co-Plaintiff info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetCommonCoPlaintiff.Request(id)).Result,
                    "edit common coplaintiff " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("list co-plaintiffs", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListCommonCoPlaintiffs.Request()).Result,
                    "list common coplaintiffs"),
                JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleCommonCoPlaintiffAddressLabelsInOneFile.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "generate address labels for multiple common coplaintiffs in one file");
        }

        [RequiresPermissionToChangeLookupDataFor("create a Common Co-Plaintiff", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateCommonCoPlaintiff.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create a Common Co-Plaintiff"));
        }

        [RequiresPermissionToChangeLookupDataFor("update Co-Plaintiff info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateCommonCoPlaintiff.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update common coplaintiff " + request.Id));
        }
    }
}