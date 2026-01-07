using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class NewspapersController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NewspapersController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete newspaper info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleNewspapersById.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple newspapers"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetNewspaper.Request(id)).Result,
                    "edit newspaper " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(_mediator.Send(new ListNewspapers.Request()).Result,
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleNewspaperAddressLabelsInOneFile.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "print address labels for multiple newspapers");
        }

        [RequiresPermissionToChangeLookupDataFor("create a newspaper", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateNewspaper.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create a newspaper"));
        }

        [RequiresPermissionToChangeLookupDataFor("update newspaper info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateNewspaper.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update newspaper " + request.Id));
        }
    }
}