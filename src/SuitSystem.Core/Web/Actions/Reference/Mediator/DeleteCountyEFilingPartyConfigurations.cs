using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteCountyEFilingPartyConfigurations : RequestHandler<DeleteCountyEFilingPartyConfigurations.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCountyEFilingPartyConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(Request source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            _mediator.Send(new ClearCountyPartyConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, county)).Wait();
            _mediator.Send(new ClearCountyPartyConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, county)).Wait();
            return Alert.Success("Successfully deleted all party configurations");
        }

        protected override Alert Handle(Request request)
        {
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(int countyId)
            {
                CountyId = countyId;
            }

            public int CountyId { get; }
        }
    }
}