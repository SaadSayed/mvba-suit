using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetEnterprisePropertyAccountFromRavenDb : RequestHandler<GetEnterprisePropertyAccountFromRavenDb.Request, EnterprisePropertyAccount>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEnterprisePropertyAccountFromRavenDb(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        [CanBeNull]
        private EnterprisePropertyAccount Get(string enterprisePropertyAccountId)
        {
            if (enterprisePropertyAccountId is null)
            {
                return null;
            }

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var fullyQualifiedRavenDbId = enterprisePropertyAccountId.ToFullyQualifiedRavenDbId<EnterprisePropertyAccount>();

                var epa = session
                    .Query<EnterprisePropertyAccount>(nameof(PropertyAccountIndex))
                    .Customize(x => x.NoCaching())
                    .FirstOrDefault(x => x.Id == fullyQualifiedRavenDbId);
                return epa;
            }
        }

        protected override EnterprisePropertyAccount Handle(Request request)
        {
            return Get(request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EnterprisePropertyAccount>
        {
            public Request(string enterprisePropertyAccountId)
            {
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
            }

            public string EnterprisePropertyAccountId { get; }
        }
    }
}