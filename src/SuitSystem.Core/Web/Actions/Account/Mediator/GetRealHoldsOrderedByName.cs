using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetRealHoldsOrderedByName : RequestHandler<GetRealHoldsOrderedByName.Request, IOrderedEnumerable<Hold>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetRealHoldsOrderedByName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override IOrderedEnumerable<Hold> Handle(Request request)
        {
            return _mediator.GetAllHolds()
                .Where(x => !x.ReportingOnly)
                .OrderBy(x => x.Name);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<Hold>>
        {
        }
    }
}