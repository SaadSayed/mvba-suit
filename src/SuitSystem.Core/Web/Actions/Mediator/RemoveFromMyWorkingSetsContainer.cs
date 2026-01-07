using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class RemoveFromMyWorkingSetsContainer : RequestHandler<RemoveFromMyWorkingSetsContainer.Request, Alert>
    {
        private readonly IMediator _mediator;

        private readonly IRepository _repository;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveFromMyWorkingSetsContainer(
            IRepository repository,
            IMediator mediator,
            ISaveService saveService)
        {
            _repository = repository;
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert RemoveFromMyWorkingSets(WorkingSetType workingSetType, int workingSetId)
        {
            return workingSetType.RemoveFromMyWorkingSets(_repository, _mediator, _saveService, workingSetId);
        }

        protected override Alert Handle(Request request)
        {
            return RemoveFromMyWorkingSets(
                request.WorkingSetType,
                request.WorkingSetId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(WorkingSetType workingSetType, int workingSetId)
            {
                WorkingSetType = workingSetType;
                WorkingSetId = workingSetId;
            }

            public WorkingSetType WorkingSetType { get; }
            public int WorkingSetId { get; }
        }
    }
}