using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SuitCoPlaintiffsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SuitCoPlaintiffsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteSuitCoPlaintiffByIdAngular.Request(id)).Result,
                "delete party " + id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitCaseCoPlaintiffAngular.Request(id)).Result,
                    "edit co-plaintiff " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSuitCoPlaintiffAngular.Request(id)).Result,
                    "new co-plaintiff for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateSuitCoPlaintiffAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new co-plaintiff on case " + request.CaseId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSuitCoPlaintiffAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update co-plaintiff " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(NormalizeSuitCoPlaintiffDisplayOrderNumbersAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort coplaintiffs for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListSuitCasePartiesAngular.Request(id, SuitCaseEntityType.CoPlaintiff)).Result,
                    "show coplaintiffs to order for case " + id),
                JsonRequestBehavior.AllowGet);
        }
    }
}