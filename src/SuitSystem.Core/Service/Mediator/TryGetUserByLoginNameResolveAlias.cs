using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetUserByLoginNameResolveAlias : RequestHandler<TryGetUserByLoginNameResolveAlias.Request, User>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string ErrorEmptyOrNullImpactLogin = "iMPACT login could not be verified.";
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly ICachingRepository _cachingRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetUserByLoginNameResolveAlias(
            ICachingRepository cachingRepository,
            IMediator mediator)
        {
            _cachingRepository = cachingRepository;
            _mediator = mediator;
        }

        [CanBeNull]
        protected override User Handle(Request request)
        {
            var loginName = request.LoginName;
            if (request.LoginName.IsNullOrEmpty(true))
            {
                return null;
            }

            var slashIndex = loginName.LastIndexOf('\\');
            if (slashIndex != -1)
            {
                loginName = loginName.Substring(slashIndex + 1);
            }

            if (string.IsNullOrEmpty(loginName))
            {
                aeridyAndDeveloperLogger.Warn("Unable to find an iMPACT user with empty or null name");
                throw new ArgumentException(ErrorEmptyOrNullImpactLogin);
            }

            var userByLoginName = _cachingRepository.TryGetByKey<User>(loginName);
            if (request.ResolveAlias)
            {
                userByLoginName = _mediator.Send(new ResolveUserAlias.Request(userByLoginName)).Result;
            }

            return userByLoginName;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IDomainQuery<User>, IRequest<User>
        {
            private readonly string _loginName;

            public Request(string loginName, bool resolveAlias = true)
            {
                ResolveAlias = resolveAlias;
                _loginName = loginName;
            }

            public bool ResolveAlias { get; }

            public string LoginName => _loginName;

            public Expression<Func<User, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.LoginName == _loginName;
            }
        }
    }
}