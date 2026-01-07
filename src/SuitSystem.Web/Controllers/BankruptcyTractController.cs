using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyTractController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyTractController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("deactivate bankruptcy tract", Order = 20)]
        [BankruptcyTractUpdateTracker("deactivate", Order = 100)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateBankruptcyTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "deactivate bankruptcy tract " + request.Id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("delete bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyTractUpdateTracker("delete", Order = 100)]
        public JsonResult Delete(DeleteBankruptcyTractByIdAngular.Request request)
        {
            return AsJson(TryCatch(() =>
                {
                    var alert = _mediator.Send(request).Result;
                    TempData["alert"] = alert;
                    return alert;
                },
                "delete bankruptcy tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateTracts(CreateBankruptcyTractsAngular.Request request)
        {
            return AsJson(TryCatch(() =>
                {
                    var alert = _mediator.Send(request).Result;
                    if (alert.IsSuccess())
                    {
                        TempData["alert"] = alert;
                    }

                    return alert;
                },
                "create tracts on case " + request.CaseId));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBankruptcyTractAngular.Request(id)).Result,
                    "edit bankruptcy tract " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupBankruptcyCaseTractAngular.Request(id)).Result,
                    "new tract for Case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulateTract(PopulateBankruptcyTractFromBatchPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "populate bankruptcy " + request.CaseId + " tract from batch"));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change bankruptcy tracts", Order = 20)]
        [BankruptcyTractUpdateTracker("reactivate", Order = 100)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Reactivate(ReactivateBankruptcyTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "reactivate bankruptcy tract " + request.Id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("save bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyTractUpdateTracker("save", Order = 100)]
        public JsonResult Save(CreateBankruptcyTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save bankruptcy tract for bankruptcy case " + request.CaseId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change bankruptcy tracts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateBankruptcyTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListCaseAccounts(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBankruptcyTractsMergeViewAngular.Request(id)).Result, 
                "show bankruptcy tracts to merge for case " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListTractAccounts(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBankruptcyTractSplitViewAngular.Request(id)).Result, 
                "show bankruptcy property accounts to split for tract " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBankruptcyActiveTractListViewAngular.Request(id)).Result, 
                "show bankruptcy tracts to order " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SelectOptionsForTractsMerge(GetSelectOptionsForBankruptcyTractsMergeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "merge tracts for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(SortBankruptcyTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort tracts for bankruptcy case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Merge(MergeBankruptcyTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "merge tracts for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Order(OrderBankruptcyTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "order tracts for bankruptcy case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Split(SplitBankruptcyTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "split accounts for bankruptcy tract " + request.Id));
        }
    }
}