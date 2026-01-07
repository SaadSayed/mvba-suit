using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class IntervenorsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public IntervenorsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteSuitCasePartyByIdAngular.Request(id)).Result,
                "delete party " + id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitCasePartyAngular.Request(id)).Result, 
                "edit intervenor " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSuitCasePartyAngular.Request(id, SuitCaseEntityType.Intervenor)).Result,
                    "new intervenor for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(NormalizeSuitIntervenorDisplayOrderNumbersAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort intervenors for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListSuitCasePartiesAngular.Request(id, SuitCaseEntityType.Intervenor)).Result, 
                "show intervenors to order " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateSuitCasePartyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new intervenor on case " + request.CaseId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSuitCasePartyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update intervenor " + request.Id));
        }
    }
}