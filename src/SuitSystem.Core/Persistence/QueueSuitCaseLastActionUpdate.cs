using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class QueueSuitCaseLastActionUpdate : RequestHandler<QueueSuitCaseLastActionUpdate.Request, Notification>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public QueueSuitCaseLastActionUpdate(
            IRavenDbMessageRepository ravenDbMessageRepository,
            IMediator mediator)
        {
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _mediator = mediator;
        }

        private Notification Queue(string loginName, IEnumerable<SuitLastAction> lastActions)
        {
            var suitLastActions = lastActions.Where(x => !string.IsNullOrEmpty(x.EnterprisePropertyAccountId)).ToList();

            var validLastActions = new List<SuitLastAction>();
            foreach (var lastAction in suitLastActions)
            {
                var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(lastAction.EnterprisePropertyAccountId);
                if (!(enterprisePropertyAccount is null))
                {
                    validLastActions.Add(lastAction);
                    continue;
                }

                var oneOffPropertyAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(lastAction.EnterprisePropertyAccountId)).Result;
                if (!(oneOffPropertyAccount is null))
                {
                    validLastActions.Add(lastAction);
                }
            }

            validLastActions // force any collection modifications to complete before proceeding - bugz 51084, but after current web-action finishes to prevent race condition bugz 165776
                .ForEach(x => _ravenDbMessageRepository.Save(new UpdateSuitLastActionAsync.Request(x), loginName, runAfter: _mediator.CurrentDateTime().AddMinutes(2)));
            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return Queue(request.LoginName, request.LastActions);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(string loginName, IEnumerable<SuitLastAction> lastActions)
            {
                LoginName = loginName;
                LastActions = lastActions;
            }

            public string LoginName { get; }
            public IEnumerable<SuitLastAction> LastActions { get; }
        }
    }
}