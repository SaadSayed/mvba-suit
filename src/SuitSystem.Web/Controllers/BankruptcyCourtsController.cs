using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyCourtsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCourtsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }


        [RequiresPermissionToChangeBankruptcyLookupDataFor("delete bankruptcy court info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteMultipleBankruptcyCourtsById.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple bankruptcy courts"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyCourtModel.Request(id)).Result,
                    "edit bankruptcy court " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyCourts.Request()).Result,
                    "list bankruptcy courts "),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToChangeBankruptcyLookupDataFor("create bankruptcy court info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateBankruptcyCourt.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save bankruptcy court " + request.StateKey + " " + request.City + " " + request.District + " " + request.Division));
        }

        [RequiresPermissionToChangeBankruptcyLookupDataFor("update bankruptcy court info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyCourt.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy court " + request.Id));
        }
    }
}