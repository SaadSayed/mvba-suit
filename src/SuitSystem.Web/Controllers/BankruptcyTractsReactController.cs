using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyTractsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyTractsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedBankruptcyTractsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy tracts"));
        }

        [RequiresPermissionToChangeBankruptcies("create bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateTracts(CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create tracts on bankruptcy case " + request.BankruptcyCaseId));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyTractReact.Request(id)).Result,
                    "get bankruptcy tract " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToChangeBankruptcies("change bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult SetIsActive(ChangeBankruptcyTractIsActive.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "change is-active state for bankruptcy tract " + request.Id));
        }

        [RequiresPermissionToChangeBankruptcies("create bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyTractUpdateTracker("save", Order = 100)]
        public JsonResult Create(CreateBankruptcyTractReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create bankruptcy tract for bankruptcy case " + request.BankruptcyCaseId));
        }
        
        [RequiresPermissionToChangeBankruptcies("update bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyTractReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy tract " + request.Id));
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyCaseTractsReact.Request(id)).Result, 
                "list tracts for bankruptcy case " + id), JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult NormalizeDisplayOrderNumbers(NormalizeBankruptcyTractDisplayOrderNumbersReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "normalize bankruptcy case tracts"));
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Merge(MergeBankruptcyTractsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "merge tracts for bankruptcy case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Order(OrderBankruptcyTractsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "order tracts for bankruptcy case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Split(SplitBankruptcyTractsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "split accounts on bankruptcy tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult GetBatchAccountsNotOnBankruptcy(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBatchAccountsNotOnBankruptcyReact.Request(id)).Result,
                "get batch accounts not on bankruptcy case" + id),
                JsonRequestBehavior.AllowGet);
        }
    }
}