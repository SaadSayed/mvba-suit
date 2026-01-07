using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Operations.Indexes;

using SuitSystem.Core.Common;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetAsyncNotificationsForUser : RequestHandler<GetAsyncNotificationsForUser.Request, IList<Alert>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAsyncNotificationsForUser(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private IList<Alert> Get([NotNull] User owner)
        {
            if (EnvironmentExtensions.IsProgrammerBox() || EnvironmentExtensions.IsBuildServer())
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var indexDefinition = session.Advanced.DocumentStore.Maintenance.Send(new GetIndexOperation(nameof(AsyncNotificationsIndex)));
                    if (indexDefinition is null)
                    {
                        return new List<Alert>(); // index does not exist -- should only happen in tests
                    }
                }
            }

            List<AsyncNotificationsIndex.AsyncNotificationRow> notifications;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                notifications = session.Query<AsyncNotificationsIndex.AsyncNotificationRow, AsyncNotificationsIndex>()
                    .Where(x => x.UserKey == owner.Key)
                    .OrderByDescending(x => x.Date)
                    .ToList();
            }

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var item in notifications)
                {
                    session.Delete<RavenAsyncNotification>(item.Id);
                }
                session.SaveChanges("remove async notifications for user "+owner.Key);
            }

            return notifications.Select(x => x.Alert).ToList();
        }

        protected override IList<Alert> Handle(Request request)
        {
            return Get(request.User);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<Alert>>
        {
            public Request(User user = null)
            {
                User = user;
            }

            public User User { get; }
        }
    }
}