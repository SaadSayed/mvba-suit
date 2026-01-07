using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class EFilingConfigurationsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EFilingConfigurationsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CopyEFilingConfiguration(CopyEFilingConfigurationAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "copy efiling configuration for county " + request.CountyId));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PasteEFilingConfiguration(SelectedEFilingCodes selectedEFilingCodes)
        {
            return AsJson(TryCatch(() => _mediator.Send(new PasteEFilingConfigurationAngular.Request(selectedEFilingCodes)).Result,
                "paste efiling configuration with StateCourtId " + selectedEFilingCodes.StateCourtId));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PasteFilingCodeConfigurations(SelectedEFilingCodes selectedEFilingCodes)
        {
            return AsJson(TryCatch(() => _mediator.Send(new PasteFilingCodeConfigurationsAngular.Request(selectedEFilingCodes)).Result,
                "paste filing code configurations with StateCourtId " + selectedEFilingCodes.StateCourtId));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PastePartyConfigurations(SelectedEFilingCodes selectedEFilingCodes)
        {
            return AsJson(TryCatch(() => _mediator.Send(new PastePartyConfigurationsAngular.Request(selectedEFilingCodes)).Result,
                "paste party configurations with StateCourtId " + selectedEFilingCodes.StateCourtId));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveEFilingConfiguration(EFilingConfigurationModel eFilingConfigurationModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SaveEFilingConfigurationAngular.Request(eFilingConfigurationModel)).Result,
                "save efiling configuration with FilingType " + eFilingConfigurationModel.FilingType));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveFilingCodeConfiguration(SelectedEFilingCodes selectedEFilingCodes)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SaveFilingCodeConfigurationAngular.Request(selectedEFilingCodes)).Result,
                "save filing code configuration with FilingType " + selectedEFilingCodes.FilingType));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ClearFilingCodeConfiguration(ClearFilingCodeConfigurationAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "clear filing code configuration with FilingType " + request.FilingType));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SavePartyConfiguration(SelectedEFilingCodes selectedEFilingCodes)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SavePartyConfigurationAngular.Request(selectedEFilingCodes)).Result,
                "save party configuration with FilingType " + selectedEFilingCodes.FilingType));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeletePartyConfigurations(DeletePartyConfigurationsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete party configurations " + request.FilingType));
        }

        [RequiresPermissionToChangeLookupDataFor("update eFile Texas configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteFilingCodeConfigurations(SelectedEFilingCodes selectedEFilingCodes)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteFilingCodeConfigurationsAngular.Request(selectedEFilingCodes)).Result,
                "delete filing code configurations " + selectedEFilingCodes.FilingType));
        }
    }
}