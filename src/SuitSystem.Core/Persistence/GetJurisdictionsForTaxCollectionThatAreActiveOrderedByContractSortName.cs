using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName : RequestHandler<GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.Request, IEnumerable<Jurisdiction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override IEnumerable<Jurisdiction> Handle(Request request)
        {
            var orderedEnumerable = _mediator.Send(new GetJurisdictionsOrderedByContractSortName.Request()).Result;
            return FilterJurisdictions(orderedEnumerable);
        }

        public static IEnumerable<Jurisdiction> FilterJurisdictions(IEnumerable<Jurisdiction> orderedEnumerable)
        {
            return orderedEnumerable
                .Where(x => !x.Inactive)
                .Where(x => x.IsTaxCollectionJurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Jurisdiction>>
        {
        }
    }
}