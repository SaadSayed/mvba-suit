using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteStateCourtEFilingPartyConfigurations : RequestHandler<DeleteStateCourtEFilingPartyConfigurations.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteStateCourtEFilingPartyConfigurations(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private Alert Save(Request source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            StateCourt stateCourt = null;
            if (source.StateCourtId.HasValue)
            {
                stateCourt = _mediator.GetStateCourt(source.StateCourtId.Value);
            }

            var filingType = EFileTexasFilingType.GetFor(source.FilingType);

            foreach (var otherStateCourtId in source.StateCourtIds)
            {
                var otherStateCourt = _mediator.GetStateCourt(otherStateCourtId);
                if (!(stateCourt is null) && otherStateCourt.EFileTexasCaseCategory(county)?.Name == stateCourt.EFileTexasCaseCategory(county)?.Name)
                {
                    var configurations = otherStateCourt.EFileTexasPartyTypeConfigurations.Where(x => x.County == county && x.FilingType == filingType).ToList();
                    foreach (var config in configurations)
                    {
                        var configuration = config;
                        county.EFileTexasPartyTypeConfigurations.Remove(configuration);
                        otherStateCourt.EFileTexasPartyTypeConfigurations.Remove(configuration);
                        _repository.Delete(configuration);
                    }
                }
            }

            return Alert.Success("Successfully deleted all party configurations");
        }

        protected override Alert Handle(Request request)
        {
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(int countyId, int? stateCourtId, string filingType, List<int> stateCourtIds)
            {
                CountyId = countyId;
                StateCourtId = stateCourtId;
                FilingType = filingType;
                StateCourtIds = stateCourtIds;
            }

            public int CountyId { get; }
            public int? StateCourtId { get; }
            public string FilingType { get; }
            public List<int> StateCourtIds { get; }
        }
    }
}