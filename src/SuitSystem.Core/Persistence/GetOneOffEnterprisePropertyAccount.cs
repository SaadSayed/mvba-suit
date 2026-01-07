using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetOneOffEnterprisePropertyAccount : RequestHandler<GetOneOffEnterprisePropertyAccount.Request, OneOffEnterprisePropertyAccount>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetOneOffEnterprisePropertyAccount(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        [CanBeNull]
        protected override OneOffEnterprisePropertyAccount Handle(Request request)
        {
            if (request.OneOffEnterprisePropertyAccountId is null)
            {
                return null;
            }

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var fullyQualifiedRavenDbId = request.OneOffEnterprisePropertyAccountId.ToFullyQualifiedRavenDbId<OneOffEnterprisePropertyAccount>();

                var epa = session
                    .Query<OneOffEnterprisePropertyAccount>(nameof(OneOffPropertyAccountIndex))
                    .Customize(x => x.NoCaching())
                    .Customize(x => x.WaitForNonStaleResults())
                    .FirstOrDefault(x => x.Id == fullyQualifiedRavenDbId);
                return epa;
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<OneOffEnterprisePropertyAccount>
        {
            public Request(string oneOffEnterprisePropertyAccountId)
            {
                OneOffEnterprisePropertyAccountId = oneOffEnterprisePropertyAccountId;
            }

            public string OneOffEnterprisePropertyAccountId { get; }
        }
    }
}