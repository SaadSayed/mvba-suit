using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateWorkingSetDisplayOrderNumbers : RequestHandler<UpdateWorkingSetDisplayOrderNumbers.Request>
    {
        private readonly IDisplayOrderService _displayOrderService;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateWorkingSetDisplayOrderNumbers(
            IRepository repository,
            IDisplayOrderService displayOrderService)
        {
            _repository = repository;
            _displayOrderService = displayOrderService;
        }

        protected override void Handle(Request request)
        {
            request.WorkingSetType.UpdateDisplayOrderNumbers(_repository, request.WorkingSetContainer, _displayOrderService, request.CaseIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(WorkingSetType workingSetType, IWorkingSetContainer workingSetContainer, IReadOnlyCollection<int> caseIds)
            {
                WorkingSetType = workingSetType;
                WorkingSetContainer = workingSetContainer;
                CaseIds = caseIds;
            }

            public WorkingSetType WorkingSetType { get; }
            public IWorkingSetContainer WorkingSetContainer { get; }
            public IReadOnlyCollection<int> CaseIds { get; }
        }
    }
}