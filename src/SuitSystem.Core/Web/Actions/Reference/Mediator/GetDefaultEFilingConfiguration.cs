using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetDefaultEFilingConfiguration : RequestHandler<GetDefaultEFilingConfiguration.Request, EFilingConfigurationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDefaultEFilingConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFilingConfigurationModel Get()
        {
            var selectedEFileTexasCodes = _mediator.Send(new GetEFileTexasDefaultSettings.Request()).Result;
            return _mediator.Send(new PopulateEFileTexasConfiguration.Request(selectedEFileTexasCodes, selectedEFileTexasCodes.FilingType == EFileTexasFilingType.Initial.Key)).Result;
        }

        protected override EFilingConfigurationModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingConfigurationModel>
        {
        }
    }
}