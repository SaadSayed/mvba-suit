using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetLegalAssistantByLoginNameResolveAlias : RequestHandler<TryGetLegalAssistantByLoginNameResolveAlias.Request, LegalAssistant>
    {
        private readonly IMediator _mediator;

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetLegalAssistantByLoginNameResolveAlias(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        [CanBeNull]
        protected override LegalAssistant Handle(Request request)
        {
            if (request.LoginName.IsNullOrEmpty(true))
            {
                return null;
            }

            var result = _repository.TryGet(request);
            if (request.ResolveAlias)
            {
                result = _mediator.Send(new TryResolveLegalAssistantAlias.Request(result)).Result;
            }

            return result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IDomainQuery<LegalAssistant>, IRequest<LegalAssistant>
        {
            private readonly string _loginName;

            public Request(string loginName, bool resolveAlias = true)
            {
                ResolveAlias = resolveAlias;
                _loginName = loginName;
            }

            public bool ResolveAlias { get; }

            public string LoginName => _loginName;

            public Expression<Func<LegalAssistant, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.LoginName == _loginName;
            }
        }
    }
}