using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class RemoveMultipleCasesFromWorkingSet : RequestHandler<RemoveMultipleCasesFromWorkingSet.Request, Tuple<HashSet<Case>, Notification>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveMultipleCasesFromWorkingSet(
            IRepository repository,
            ISystemService systemService,
            IMediator mediator)
        {
            _repository = repository;
            _systemService = systemService;
            _mediator = mediator;
        }

        private Tuple<HashSet<Case>, Notification> Remove(IEnumerable<Case> cases, IWorkingSetContainer workingSetContainer)
        {
            var casesThatCannotBeRemoved = new HashSet<Case>();
            var notification = new Tuple<HashSet<Case>, Notification>(casesThatCannotBeRemoved, Notification.Empty);
            foreach (var @case in cases)
            {
                var result = workingSetContainer.WorkingSetType.CanCaseBeRemovedFromTheWorkingSet(workingSetContainer, @case);
                if (!result.IsSuccess())
                {
                    casesThatCannotBeRemoved.Add(@case);
                    notification = new Tuple<HashSet<Case>, Notification>(null, result.ToNotification());
                    continue;
                }

                workingSetContainer.WorkingSetType.DeleteFromIWorkingSet(_repository, _mediator, _systemService, workingSetContainer, @case);
            }

            return new Tuple<HashSet<Case>, Notification>(casesThatCannotBeRemoved, notification.Item2);
        }

        protected override Tuple<HashSet<Case>, Notification> Handle(Request request)
        {
            return Remove(request.CaseIds, request.WorkingSetContainer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<HashSet<Case>, Notification>>
        {
            public Request(IEnumerable<Case> caseIds, IWorkingSetContainer workingSetContainer)
            {
                CaseIds = caseIds;
                WorkingSetContainer = workingSetContainer;
            }

            public IEnumerable<Case> CaseIds { get; }
            public IWorkingSetContainer WorkingSetContainer { get; }
        }
    }
}