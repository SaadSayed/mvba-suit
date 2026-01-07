using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsForTaxCollectionOrderedByContractSortName : RequestHandler<GetJurisdictionsForTaxCollectionOrderedByContractSortName.Request, IEnumerable<Jurisdiction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionsForTaxCollectionOrderedByContractSortName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override IEnumerable<Jurisdiction> Handle(Request request)
        {
            return _mediator.Send(new GetJurisdictionsOrderedByContractSortName.Request()).Result.Where(x => x.IsTaxCollectionJurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Jurisdiction>>
        {
        }
    }
}