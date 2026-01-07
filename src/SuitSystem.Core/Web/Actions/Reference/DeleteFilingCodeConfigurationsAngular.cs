using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteFilingCodeConfigurationsAngular : RequestHandler<DeleteFilingCodeConfigurationsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteFilingCodeConfigurationsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(SelectedEFilingCodes selectedEFilingCodes)
        {
            var alert = selectedEFilingCodes.FilingType == EFileTexasFilingType.Initial.Key
                ? _mediator.Send(new DeleteCountyEFilingFilingCodeConfigurations.Request(selectedEFilingCodes)).Result
                : _mediator.Send(new DeleteStateCourtEFilingFilingCodeConfigurations.Request(selectedEFilingCodes)).Result;
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Delete(request.Codes);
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