using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class VerifyThatMyWorkingSetsContain : RequestHandler<VerifyThatMyWorkingSetsContain.Request, bool>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyThatMyWorkingSetsContain(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool Verify(WorkingSetType workingSetType, int referenceId)
        {
            var myWorkingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber();
            return myWorkingSets.Any(x => x.WorkingSetType == workingSetType && x.ReferenceId == referenceId);
        }

        protected override bool Handle(Request request)
        {
            return Verify(request.WorkingSetType, request.ReferenceId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(WorkingSetType workingSetType, int referenceId)
            {
                WorkingSetType = workingSetType;
                ReferenceId = referenceId;
            }

            public WorkingSetType WorkingSetType { get; }
            public int ReferenceId { get; }
        }
    }
}