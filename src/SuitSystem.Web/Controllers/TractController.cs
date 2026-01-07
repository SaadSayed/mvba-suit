using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Controllers
{
    public class TractController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddNonMvbaClientTaxes(AddNonMvbaClientTaxesToTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add non mvba client taxes"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddPriorSale(AddPriorSaleToTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add prior sale to tract " + request.TractId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateSuitCaseTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "deactivate tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [TractUpdateTracker("delete", Order = 100)]
        public JsonResult Delete(DeleteTractByIdAngular.Request request)
        {
            return AsJson(TryCatch(() =>
                {
                    var alert = _mediator.Send(request).Result;
                    TempData["alert"] = alert;
                    return alert;
                },
                "delete tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSuitCaseTractAngular.Request(id)).Result,
                    "setup new tract for Case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PopulateTract(PopulateTractFromBatchPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "populate tract for case " + request.CaseId + " from enterprise property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult CaseJurisdictions(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitCaseJurisdictionsAngular.Request(id)).Result,
                    "get jurisdictions for case " + id, updateUserLastAction:false),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateTracts(CreateSuitCaseTractsAngular.Request request)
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
                "create tracts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteNonMvbaClient(DeleteNonMvbaClientTaxesFromTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete intervenor taxes " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new EditSuitCaseTractAngular.Request(id)).Result,
                    "edit tract " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [TractUpdateTracker("reactivate", Order = 100)]
        public JsonResult Reactivate(ReactivateSuitCaseTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "reactivate tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [TractUpdateTracker("save", Order = 100)]
        public JsonResult Save(CreateSuitCaseTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save tract for case " + request.CaseId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSuitCaseTractAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update tract "+request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListCaseAccounts(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupMergeSuitTractsAngular.Request(id)).Result,
                    "show tracts to merge for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListTractAccounts(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSplitSuitTractAngular.Request(id)).Result,
                    "show property accounts to split for tract " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListActive(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListActiveSuitTractsAngular.Request(id)).Result,
                    "show active tracts in order for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListInactive(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListInactiveSuitTractsAngular.Request(id)).Result,
                    "show inactive tracts in order for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SelectOptionsForTractsMerge(SelectOptionsForTractsMergeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "options for merge tracts for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(SortSuitTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort tracts for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Order(OrderSuitTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "order tracts for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Merge(MergeSuitTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "merge tracts for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Split(SplitSuitTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "split accounts for tract " + request.Id));
        }
    }
}