using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class TryGetEnterprisePropertyAccount : RequestHandler<TryGetEnterprisePropertyAccount.Request, EnterprisePropertyAccount>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEnterprisePropertyAccount(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        [CanBeNull]
        private EnterprisePropertyAccount Get([CanBeNull] string enterprisePropertyAccountId)
        {
            if (enterprisePropertyAccountId is null)
            {
                return null;
            }

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                return session.Load<EnterprisePropertyAccount>(enterprisePropertyAccountId);
            }
        }

        protected override EnterprisePropertyAccount Handle(Request request)
        {
            return Get(request.SelectedEnterprisePropertyAccountId ?? request.SearchEnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EnterprisePropertyAccount>
        {
            public Request(string selectedEnterprisePropertyAccountId, string searchEnterprisePropertyAccountId)
            {
                SelectedEnterprisePropertyAccountId = selectedEnterprisePropertyAccountId;
                SearchEnterprisePropertyAccountId = searchEnterprisePropertyAccountId;
            }

            public Request(string enterprisePropertyAccountId)
            {
                SelectedEnterprisePropertyAccountId = enterprisePropertyAccountId;
            }

            public string SelectedEnterprisePropertyAccountId { get; }
            public string SearchEnterprisePropertyAccountId { get; }
        }
    }
}