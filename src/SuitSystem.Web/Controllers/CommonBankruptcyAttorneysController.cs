using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommonBankruptcyAttorneysController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonBankruptcyAttorneysController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult PrintLabels(GenerateMultipleCommonBankruptcyAttorneyAddressLabelsInOneFile.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "print labels for multiple common bankruptcy attorneys in one file");
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("delete common bankruptcy attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleCommonBankruptcyAttorneysById.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common bankruptcy attorneys"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetEditCommonBankruptcyAttorneyViewModel.Request(id)).Result,
                    "edit common bankruptcy attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListCommonBankruptcyAttorneys.Request()).Result,
                    "load common bankruptcy attorney list page"),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToChangeBankruptcyLookupDataFor("save common bankruptcy attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateCommonBankruptcyAttorney.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "save new common bankruptcy attorney " + requestModel.Name));
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("update common bankruptcy attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateCommonBankruptcyAttorney.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "update common bankruptcy attorney " + requestModel.Id));
        }
    }
}