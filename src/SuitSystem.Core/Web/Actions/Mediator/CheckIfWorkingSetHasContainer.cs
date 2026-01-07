using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CheckIfWorkingSetHasContainer : RequestHandler<CheckIfWorkingSetHasContainer.Request, Tuple<bool, Alert>>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CheckIfWorkingSetHasContainer(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override Tuple<bool, Alert> Handle(Request request)
        {
            return request.WorkingSetType.HasWorkingSetContainer(_repository, request.WorkingSetContainer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<bool, Alert>>
        {
            public Request(WorkingSetType workingSetType, WorkingSetContainer workingSetContainer)
            {
                WorkingSetType = workingSetType;
                WorkingSetContainer = workingSetContainer;
            }

            public WorkingSetType WorkingSetType { get; }
            public WorkingSetContainer WorkingSetContainer { get; }
        }
    }
}