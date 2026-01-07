using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsOrderedByContractSortName : RequestHandler<GetJurisdictionsOrderedByContractSortName.Request, IOrderedEnumerable<Jurisdiction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionsOrderedByContractSortName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override IOrderedEnumerable<Jurisdiction> Handle(Request request)
        {
            return _mediator.Send(new GetAllJurisdictions.Request()).Result.OrderBy(x => x.ContractSortName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<Jurisdiction>>
        {
        }
    }
}