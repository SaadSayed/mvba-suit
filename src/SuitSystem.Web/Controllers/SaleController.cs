using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;
using SuitSystem.Web.Controllers.Actions;

namespace SuitSystem.Web.Controllers
{
    public class SaleController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddSalesToMyWorkingSets(AddSalesToMyWorkingSetsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "add multiple sales to my working sets"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetSaleAngular.Request(id)).Result,
                    "edit sale " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Index()
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSalesAngular.Request()).Result,
                    "index sales"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Query(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSaleAngular.Request(id)).Result,
                    "search sales"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(ListSalesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "list sales"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSaleAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save sale"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSaleByIdAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete sale " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDeputy(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetDeputyAngular.Request(id)).Result,
                    "get deputy"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListTracts(string id, string referrerId)
        {
            return Json(TryCatch(() => _mediator.Send(new GetSaleTractsAngular.Request(id, referrerId)).Result,
                    "show tracts for sale " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SaleTractListUpdateTracker("save", Order = 100)]
        public JsonResult AddTracts(AddTractsToSaleAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "add tracts to sale " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SaleTractListUpdateTracker("delete", Order = 100)]
        public JsonResult RemoveTracts(RemoveSaleTractsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "remove multiple tracts from sale " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SaleTractListUpdateTracker("reactivate", Order = 100)]
        public JsonResult ReactivateTracts(ReactivateSaleTractsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reactivate tracts on sale " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SaleTractUpdateTracker("reactivate", Order = 100)]
        public JsonResult ReactivateTract(ReactivateSaleTractAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reactivate tract"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult EditSaleTract(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetSaleTractAngular.Request(id)).Result,
                    "edit sale tract " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SaleTractUpdateTracker("delete", Order = 100)]
        public JsonResult RemoveTract(RemoveSaleTractAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "remove sale tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SaleTractUpdateTracker("save", Order = 100)]
        public JsonResult UpdateSaleTract(UpdateSaleTractAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "update sale tract " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult SearchHelp()
        {
            // todo put the list on an object so we can use TryCatch
            return Json(_mediator.Send(new GetSaleSearchHelpAngular.Request()).Result,
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListCases(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new ListSaleCasesAngular.Request(id)).Result,
                    "list cases for sale " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveCases(RemoveSaleCasesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "remove multiple cases from sale " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SortCases(NormalizeSaleCaseDisplayOrderNumbersAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "normalize case display order numbers"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Order(OrderSaleCasesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "order cases for sale " + request.Id));
        }
    }
}