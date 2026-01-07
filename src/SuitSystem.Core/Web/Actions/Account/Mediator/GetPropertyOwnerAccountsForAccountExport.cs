using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyOwnerAccountsForAccountExport : RequestHandler<GetPropertyOwnerAccountsForAccountExport.Request, IEnumerable<EnterprisePropertyAccount>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyOwnerAccountsForAccountExport(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private IEnumerable<EnterprisePropertyAccount> Get(SubstantialListQueryModel queryModel)
        {
            HashSet<string> subjurisdictionKeys = null;
            if (queryModel.SelectSubjurisdictions && queryModel.SubjurisdictionKeys.Count < queryModel.Jurisdiction.Subjurisdictions.Count)
            {
                subjurisdictionKeys = queryModel.SubjurisdictionKeys.ToHashSet();
            }

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var rows = GetPropertyOwners(session, queryModel, subjurisdictionKeys, PropertyOwnersUsage.AccountExport, null);
                foreach (var row in rows.SelectMany(x => x))
                {
                    yield return row;
                }
            }
        }

        private IEnumerable<IList<EnterprisePropertyAccount>> GetPropertyOwners(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel, [CanBeNull] IReadOnlyCollection<string> subjurisdictionKeys, PropertyOwnersUsage usage, [CanBeNull] IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
        {
            var rows = _mediator.Send(new QueryPropertyOwnerData.Request(querySession, queryModel, subjurisdictionKeys, usage, selectedEnterprisePropertyAccountIds)).Result;
            return queryModel.SortBy == Option_SortBy.Name
                ? rows.OrderBy(x => x.Item1.OwnerName).Select(x => x.Item2)
                : rows.OrderByDescending(x => x.Item1.TotalDue).ThenBy(x => x.Item1.OwnerName).Select(x => x.Item2);
        }

        protected override IEnumerable<EnterprisePropertyAccount> Handle(Request request)
        {
            return Get(request.QueryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<EnterprisePropertyAccount>>
        {
            public Request(SubstantialListQueryModel queryModel)
            {
                QueryModel = queryModel;
            }

            public SubstantialListQueryModel QueryModel { get; }
        }
    }
}