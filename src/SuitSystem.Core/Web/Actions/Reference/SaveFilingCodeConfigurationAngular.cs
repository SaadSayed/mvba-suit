using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SaveFilingCodeConfigurationAngular : RequestHandler<SaveFilingCodeConfigurationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveFilingCodeConfigurationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(SelectedEFilingCodes selectedEFilingCodes)
        {
            var alert = selectedEFilingCodes.FilingType == EFileTexasFilingType.Initial.Key
                ? _mediator.Send(new SaveCountyEFilingFilingCodeConfiguration.Request(selectedEFilingCodes.CountyId, selectedEFilingCodes.EFileTexasConfigurationType, selectedEFilingCodes.FilingCodeConfiguration, selectedEFilingCodes.FilingType)).Result
                : _mediator.Send(new SaveStateCourtEFilingFilingCodeConfiguration.Request(selectedEFilingCodes.CountyId, selectedEFilingCodes.StateCourtId, selectedEFilingCodes.EFileTexasConfigurationType, selectedEFilingCodes.FilingType, selectedEFilingCodes.StateCourtIds, selectedEFilingCodes.FilingCodeConfiguration)).Result.ToAlert();
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Save(request.Codes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(SelectedEFilingCodes codes)
            {
                Codes = codes;
            }

            [TsNotNull, NotNull]
            public SelectedEFilingCodes Codes { get; }
        }
    }
}