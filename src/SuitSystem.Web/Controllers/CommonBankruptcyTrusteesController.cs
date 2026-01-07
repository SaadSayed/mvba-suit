using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommonBankruptcyTrusteesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonBankruptcyTrusteesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleCommonBankruptcyTrusteeAddressLabelsInOneFile.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "print labels for common bankruptcy trustees");
        }
        
        [RequiresPermissionToChangeBankruptcyLookupDataFor("delete common bankruptcy trustee info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleCommonBankruptcyTrusteesById.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common bankruptcy trustees"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetEditCommonBankruptcyTrusteeViewModel.Request(id)).Result,
                    "edit common bankruptcy trustee " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListCommonBankruptcyTrustees.Request()).Result,
                    "load common bankruptcy trustee list page"),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToChangeBankruptcyLookupDataFor("update common bankruptcy trustee info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateCommonBankruptcyTrustee.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new common bankruptcy trustee " + request.Name));
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("update common bankruptcy trustee info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateCommonBankruptcyTrustee.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update common bankruptcy trustee " + request.Id));
        }
    }
}