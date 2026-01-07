using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class EFileTexasCodesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EFileTexasCodesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCaseCategories(GetEFileTexasCaseCategoriesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get case categories"));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCaseTypes(GetEFileTexasCaseTypesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get case types"));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDamageAmountTypes(GetEFileTexasDamageAmountTypesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get damage amount codes"));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDocumentTypes(GetEFileTexasDocumentTypesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get document types"));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetFilerTypeCodes(GetEFileTexasFilerTypeCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get filer type codes"));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetFilingCodes(GetEFileTexasFilingCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get filing codes"));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetPartyTypes(GetEFileTexasPartyTypesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get party types"));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFileTexas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetRemedyTypes(GetEFileTexasRemedyTypesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get remedy types"));
        }
    }
}