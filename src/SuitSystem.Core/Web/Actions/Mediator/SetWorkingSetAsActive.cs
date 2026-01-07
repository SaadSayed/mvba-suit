using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class SetWorkingSetAsActive : RequestHandler<SetWorkingSetAsActive.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetWorkingSetAsActive(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Exec(WorkingSet workingSet)
        {
            var currentActiveWorkingSet = _mediator.Send(new GetCurrentWorkingSet.Request()).Result;
            return _mediator.Send(new MakeWorkingSetTheCurrentWorkingSet.Request(currentActiveWorkingSet, workingSet)).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Exec(
                request.WorkingSet);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] WorkingSet workingSet)
            {
                WorkingSet = workingSet;
            }

            public WorkingSet WorkingSet { get; }
        }
    }
}