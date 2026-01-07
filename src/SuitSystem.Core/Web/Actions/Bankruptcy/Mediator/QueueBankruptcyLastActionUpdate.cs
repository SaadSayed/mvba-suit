using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class QueueBankruptcyLastActionUpdate : RequestHandler<QueueBankruptcyLastActionUpdate.Request, Notification>
    {
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public QueueBankruptcyLastActionUpdate(
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Notification Queue(string loginName, IEnumerable<BankruptcyLastAction> lastActions)
        {
            var bankruptcyLastActions = lastActions
                .Where(x => !string.IsNullOrEmpty(x.EnterprisePropertyAccountId))
                .ToList();

            foreach (var lastAction in bankruptcyLastActions)
            {
                _ravenDbMessageRepository.Save(new UpdateBankruptcyLastActionAsync.Request(lastAction), loginName);
            }

            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return Queue(request.LoginName, request.LastActions);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(string loginName, IEnumerable<BankruptcyLastAction> lastActions)
            {
                LoginName = loginName;
                LastActions = lastActions;
            }

            public string LoginName { get; }
            public IEnumerable<BankruptcyLastAction> LastActions { get; }
        }
    }
}