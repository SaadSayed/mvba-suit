using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteStateCourtEFilingFilingCodeConfigurations : RequestHandler<DeleteStateCourtEFilingFilingCodeConfigurations.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteStateCourtEFilingFilingCodeConfigurations(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private Alert Save(SelectedEFilingCodes source)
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
                    var configurations = otherStateCourt.EFileTexasFilingCodeConfigurations.Where(x => x.County == county && x.FilingType == filingType).ToList();
                    foreach (var config in configurations)
                    {
                        var configuration = config;
                        county.EFileTexasFilingCodeConfigurations.Remove(configuration);
                        otherStateCourt.EFileTexasFilingCodeConfigurations.Remove(configuration);
                        _repository.Delete(configuration);
                    }
                }
            }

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