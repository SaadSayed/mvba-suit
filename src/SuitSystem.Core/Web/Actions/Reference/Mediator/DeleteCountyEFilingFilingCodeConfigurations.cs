using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteCountyEFilingFilingCodeConfigurations : RequestHandler<DeleteCountyEFilingFilingCodeConfigurations.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCountyEFilingFilingCodeConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(SelectedEFilingCodes source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            _mediator.Send(new ClearCountyFilingCodeConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, county)).Wait();
            _mediator.Send(new ClearCountyFilingCodeConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, county)).Wait();
            return Alert.Success("Successfully deleted all filing code configurations");
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] SelectedEFilingCodes source)
            {
                Source = source;
            }

            [NotNull]
            public SelectedEFilingCodes Source { get; }
        }
    }
}