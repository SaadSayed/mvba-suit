using System.Linq;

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
    public sealed class PasteFilingCodeConfigurationsAngular : RequestHandler<PasteFilingCodeConfigurationsAngular.Request, EFilingConfigurationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PasteFilingCodeConfigurationsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFilingConfigurationModel Paste(SelectedEFilingCodes selectedEFilingCodes)
        {
            var defaultEFilingConfig = _mediator.Send(new GetDefaultEFilingConfiguration.Request()).Result;
            selectedEFilingCodes.StateCourtId = selectedEFilingCodes.StateCourtIds.Any() ? selectedEFilingCodes.StateCourtIds.First() : (int?)null;
            var eFilingConfig = _mediator.Send(new PopulateEFileTexasConfiguration.Request(selectedEFilingCodes, selectedEFilingCodes.FilingType == EFileTexasFilingType.Initial.Key)).Result;
            _mediator.Send(new PopulateDefaultEFileTexasFilingCodes.Request(eFilingConfig.CourtCode, eFilingConfig.SuitFilingType, defaultEFilingConfig.SuitFilingType)).Wait();
            _mediator.Send(new PopulateDefaultEFileTexasFilingCodes.Request(eFilingConfig.CourtCode, eFilingConfig.TaxWarrantFilingType, defaultEFilingConfig.TaxWarrantFilingType)).Wait();
            _mediator.Send(new SetEFilingConfig.Request(eFilingConfig, selectedEFilingCodes)).Wait();

            eFilingConfig.Alert = selectedEFilingCodes.FilingType == EFileTexasFilingType.Initial.Key
                ? _mediator.Send(new SaveCountyEFilingFilingCodeConfigurations.Request(eFilingConfig)).Result.ToAlert("Successfully updated EFiling Filing Code configurations for the County.")
                : _mediator.Send(new SaveStateCourtEFilingFilingCodeConfigurations.Request(eFilingConfig)).Result.ToAlert("Successfully updated EFiling Filing Code configurations for the Courts.");
            return eFilingConfig;
        }

        protected override EFilingConfigurationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFilingConfigurationModel
                {
                    Alert = alert
                };
            }
            return Paste(request.Codes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingConfigurationModel>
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