using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToWorkingSet : RequestHandler<ConvertToWorkingSet.Request, WorkingSet>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToWorkingSet(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSet Convert(WorkingSetModel2 source, bool active)
        {
            var workingSet = new WorkingSet
            {
                Name = source.Name,
                WorkingSetType = WorkingSetType.GetFor(source.WorkingSetType),
                IsCurrent = active,
                Owner = _mediator.CurrentUser(),
                DisplayOrderNumber = int.MaxValue
            };
            return workingSet;
        }

        protected override WorkingSet Handle(Request request)
        {
            return Convert(request.Source, request.Active);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSet>
        {
            public Request([NotNull] WorkingSetModel2 source, bool active = false)
            {
                Source = source;
                Active = active;
            }

            [NotNull]
            public WorkingSetModel2 Source { get; }
            public bool Active { get; }
        }
    }
}