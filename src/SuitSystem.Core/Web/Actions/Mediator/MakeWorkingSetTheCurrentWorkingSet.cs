using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class MakeWorkingSetTheCurrentWorkingSet : RequestHandler<MakeWorkingSetTheCurrentWorkingSet.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MakeWorkingSetTheCurrentWorkingSet(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Exec([NotNull] WorkingSet currentActiveWorkingSet, [NotNull] WorkingSet newActiveWorkingSet)
        {
            if (currentActiveWorkingSet == newActiveWorkingSet)
            {
                return Alert.Empty();
            }

            newActiveWorkingSet.IsCurrent = true;
            var alert = _mediator.SaveToSqlServer(newActiveWorkingSet);
            if (alert.IsSuccess())
            {
                if (currentActiveWorkingSet.Id > 0)
                {
                    currentActiveWorkingSet.IsCurrent = false;
                    alert = _mediator.SaveToSqlServer(currentActiveWorkingSet);
                }
            }

            return alert;
        }

        protected override Alert Handle(Request request)
        {
            return Exec(
                request.CurrentActiveWorkingSet,
                request.NewActiveWorkingSet
            );
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] WorkingSet currentActiveWorkingSet, [NotNull] WorkingSet newActiveWorkingSet)
            {
                CurrentActiveWorkingSet = currentActiveWorkingSet;
                NewActiveWorkingSet = newActiveWorkingSet;
            }

            [NotNull]
            public WorkingSet CurrentActiveWorkingSet { get; }
            [NotNull]
            public WorkingSet NewActiveWorkingSet { get; }
        }
    }
}