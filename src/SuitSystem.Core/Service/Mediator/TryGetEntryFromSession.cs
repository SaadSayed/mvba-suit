using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetEntryFromSession : RequestHandler<TryGetEntryFromSession.Request, object>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEntryFromSession(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        [CanBeNull]
        protected override object Handle(Request request)
        {
            var loginName = request.UserLoginName ?? _mediator.CurrentUser().LoginName;
            try
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var results = session.Query<UserSessionInfoRow, UserSessionInfoIndex>()
                        .Customize(x => x.WaitForNonStaleResults())
                        .Where(x => x.UserLogin == loginName && x.Key == request.Key)
                        .ToList();

                    if (!results.Any())
                    {
                        return null;
                    }

                    var id = results.First().Id;
                    var userSessionInfo = _ravenDbRepository.Get<UserSessionInfo>(id);
                    return userSessionInfo?.Data;
                }
            }
            catch (Exception ex)
            {
                aeridyAndDeveloperLogger.Error("Error getting Session key '" + request.Key + "' for " + loginName, ex);
                return null;
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<object>
        {
            public Request(string key, string userLoginName = null)
            {
                Key = key;
                UserLoginName = userLoginName;
            }

            public string Key { get; }
            public string UserLoginName { get; }
        }
    }
}