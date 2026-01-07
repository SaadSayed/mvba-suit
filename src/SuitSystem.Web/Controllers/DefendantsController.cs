using System.Web.Mvc;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

using PopulateCommonDefendantAngularModel = SuitSystem.Core.Web.Actions.Suit.PopulateCommonDefendantModel;

namespace SuitSystem.Web.Controllers
{
    public class DefendantsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DefendantsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateDefendantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "deactivate defendant " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteDefendantByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete defendant " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListActive(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListActiveDefendantsAngular.Request(id)).Result,
                    "show active defendants in order for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListInactive(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListInactiveDefendantsAngular.Request(id)).Result,
                    "show inactive defendants in order for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(NormalizeSuitDefendantDisplayOrderNumbersAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort defendants for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveComment(SaveDefendantCommentAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save comment " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitCaseDefendantAngular.Request(id)).Result,
                    "edit defendant " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSuitDefendantAngularModel.Request(id)).Result,
                    "create new defendant on case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ParseDefendantName(ParseDefendantNameAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result.MapTo<NamePartsWithAlert>(),
                "parse defendant name: " + request.Name));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PopulateCommonDefendant(PopulateCommonDefendantAngularModel.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "populate defendant from common defendant " + request.CommonDefendantId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Reactivate(ReactivateSuitCaseDefendantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "reactivate defendant " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateSuitCaseDefendantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "create new defendant on case " + request.CaseId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSuitCaseDefendantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save defendant " + request.Id));
        }
    }
}