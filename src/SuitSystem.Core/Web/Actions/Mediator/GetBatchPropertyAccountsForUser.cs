using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetBatchPropertyAccountsForUser : RequestHandler<GetBatchPropertyAccountsForUser.Request, IEnumerable<EnterprisePropertyAccount>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBatchPropertyAccountsForUser(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private IEnumerable<EnterprisePropertyAccount> GetFor(User user)
        {
            List<string> enterpriseIds;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var batchQuery = session.Query<RavenBatch, BatchSearchIndex>()
                    .Where(x => x.OwnerLoginName == user.LoginName);
                var batches = session.GetAllFrom(batchQuery).ToList();
                enterpriseIds = batches
                    .SelectMany(x => x.EnterprisePropertyAccountIds)
                    .Distinct()
                    .ToList();
            }

            if (enterpriseIds.Count == 0)
            {
                return new List<EnterprisePropertyAccount>();
            }

            return _mediator.GetEnterprisePropertyAccountsInOrder(enterpriseIds, searchIfLoadFails:false);
        }

        protected override IEnumerable<EnterprisePropertyAccount> Handle(Request request)
        {
            return GetFor(request.User);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<EnterprisePropertyAccount>>
        {
            public Request(User user)
            {
                User = user;
            }

            public User User { get; }
        }
    }
}