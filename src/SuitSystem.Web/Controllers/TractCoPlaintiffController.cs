using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class TractCoPlaintiffController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractCoPlaintiffController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult AddAmounts(AddSuitCaseTractCoPlaintiffAmountsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "add amounts to tract co-plaintiff " + request.TractCoPlaintiffId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetSuitCaseTractCoPlaintiffAngular.Request(id)).Result,
                    "edit tract co-plaintiff " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSuitCaseTractCoPlaintiffAngular.Request(id)).Result,
                    "start new tract co-plaintiff on tract " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSuitCaseTractCoPlaintiffIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete property account " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateSuitCaseTractCoPlaintiffAngular.Request m)
        {
            // for some reason this particular variable cannot be named "request" otherwise the model binding fails and you get an empty object
            // see: https://stackoverflow.com/questions/10743908/model-binding-not-working
            return Json(TryCatch(() => _mediator.Send(m).Result,
                "save tract co-plaintiff"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteAmount(DeleteSuitCaseTractCoPlaintiffAmountByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete tract co plaintiff " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteAll(DeleteAllSuitCaseTractCoPlaintiffAmountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete all tract co-plaintiff amounts from tract co-plaintiff " + request.TractCoPlaintiffId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteForYear(DeleteSuitCaseTractCoPlaintiffAmountForYearAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete tract co-plaintiff amounts for specific year from tract co-plaintiff " + request.TractCoPlaintiffId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSuitCaseTractCoPlaintiffAngular.Request m)
        {
            // for some reason this particular variable cannot be named "request" otherwise the model binding fails and you get an empty object
            // see: https://stackoverflow.com/questions/10743908/model-binding-not-working
            return Json(TryCatch(() => _mediator.Send(m).Result,
                "update tract co-plaintiff"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateAmounts(UpdateSuitCaseTractCoPlaintiffAmountsAngular.Request r)
        {
            // for some reason this particular variable cannot be named "request" otherwise the model binding fails and you get an empty object
            return Json(TryCatch(() => _mediator.Send(r).Result,
                "update tract co-plaintiff amounts"));
        }
    }
}