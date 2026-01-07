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
    public sealed class SavePartyConfigurationAngular : RequestHandler<SavePartyConfigurationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SavePartyConfigurationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(SelectedEFilingCodes selectedEFilingCodes)
        {
            var alert = EFileTexasFilingType.GetFor(selectedEFilingCodes.FilingType) == EFileTexasFilingType.Initial
                ? _mediator.Send(new SaveCountyEFilingPartyConfiguration.Request(selectedEFilingCodes)).Result
                : _mediator.Send(new SaveStateCourtEFilingPartyConfiguration.Request(selectedEFilingCodes)).Result.ToAlert();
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