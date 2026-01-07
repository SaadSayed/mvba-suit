using System;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyCaseReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCaseReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyCaseReact.Request(id)).Result,
                    "get bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateInput(false)]
        [DoesNotWriteToSqlServer]
        public JsonResult PopulateBankruptcyCaseModel(ConvertPacerTextToBankruptcyCaseReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "extract header info from PACER data - " + Environment.NewLine + Environment.NewLine + request.PacerSummary));
        }
        
        [RequiresPermissionToChangeBankruptcies("create bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateInput(false)]
        [BankruptcyCaseUpdateTracker("save", Order = 100)]
        public JsonResult Create(CreateBankruptcyCaseReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create new bankruptcy case"));
        }
        
        [RequiresPermissionToChangeBankruptcies("update bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        [BankruptcyCaseUpdateTracker("update", Order = 100)]
        public JsonResult Update(UpdateBankruptcyCaseReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy case " + request.Id));
        }

        // [DoesNotWriteToSqlServer]
        // [RedirectIfTheIdIsZero(typeof(BankruptcyCase), "id", Order = 10)]
        // public JsonResult Details(string id)
        // {
        //     return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyCaseViewModelAngular.Request(id)).Result,
        //             "load bankruptcy case page " + id),
        //         JsonRequestBehavior.AllowGet);
        // }

        [RequiresAdminPermissionFor("delete bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Delete)]
        [BankruptcyCaseUpdateTracker("delete", Order = 100)]
        public JsonResult Delete(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new DeleteBankruptcyCaseByIdReact.Request(id)).Result,
                "delete bankruptcy case " + id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListLinkedSuits(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListSuitCasesLinkedToBankruptcyCaseReact.Request(id)).Result,
                "list suits for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SearchSuitsForBankruptcyCase(SearchSuitsForBankruptcyCaseReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "search suits for bankruptcy case " + request.Id));
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddSuitsToBankruptcyCase(AddSuitsToBankruptcyCaseReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "link suits to bankruptcy case " + request.BankruptcyCaseId));
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveMultipleSuitsFromBankruptcyCase(RemoveMultipleSuitsFromBankruptcyCaseReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "remove multiple suits from bankruptcy case " + request.CaseIds));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult ShowTaxes(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ShowChangedBankruptcyTaxesReact.Request(id)).Result,
                    "check taxes for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToChangeBankruptcies("update bankruptcy taxes", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult UpdateTaxes(UpdatedBankruptcyTaxesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save tax updates for bankruptcy case " + request.Id));
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToSendLastActions("send last actions for a bankruptcy case")]
        public JsonResult SendLastAction(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new SendBankruptcyLastActionsReact.Request(id)).Result,
                "send last actions for the bankruptcy case " + id));
        }
    }
}