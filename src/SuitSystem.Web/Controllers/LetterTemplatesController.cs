using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class LetterTemplatesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LetterTemplatesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetLetterTemplate.Request(id)).Result,
                    "edit letter template " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToRequestMassMailFor("list letter templates", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetMailoutLetterTemplateList()
        {
            return AsReactJson(_mediator.Send(new ListLetterTemplates.Request()).Result,
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToRequestMassMailFor("create letter template", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateLetterTemplate.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create new letter template"));
        }

        [RequiresPermissionToRequestMassMailFor("update letter template", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateLetterTemplate.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update letter template " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult NormalizeDisplayOrderNumbers(NormalizeLetterTemplateDisplayOrderNumbers.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "normalize letter template display order numbers"));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult SetIsActive(ChangeLetterTemplateIsActive.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "change is-active state for letter template " + request.Id));
        }
    }
}