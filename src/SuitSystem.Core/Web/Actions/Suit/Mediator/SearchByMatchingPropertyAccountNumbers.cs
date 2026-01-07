using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class SearchByMatchingPropertyAccountNumbers : RequestHandler<SearchByMatchingPropertyAccountNumbers.Request, HashSet<int>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchByMatchingPropertyAccountNumbers(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private HashSet<int> Search(Case @case, uint maxResultsToReturn)
        {
            var matchingCaseIds = new HashSet<int>();
            var tractPropertyAccounts = @case.ActiveTracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).ToList();
            if (tractPropertyAccounts.Any())
            {
                var terms = tractPropertyAccounts.Select(x => x.AccountNumber).ToArray();
                foreach (var termSet in terms.InSetsOf(20))
                {
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<RavenBankruptcyCaseTract>(nameof(BankruptcyCaseTractSearchIndex));
                        query = termSet.Aggregate(query, (current, term) => current.Search(x => x.TractPropertyAccountAccountNumbers, term, options:SearchOptions.Or));

                        var bankruptcyCases = session.GetAllFrom(query, maxResultsToReturn).ToList();
                        bankruptcyCases.ForEach(x => matchingCaseIds.Add(x.BankruptcyCaseId));
                    }
                }
            }

            return matchingCaseIds;
        }

        protected override HashSet<int> Handle(Request request)
        {
            return Search(request.Case, request.MaxResultsToReturn);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<HashSet<int>>
        {
            public Request(Case @case, uint maxResultsToReturn)
            {
                Case = @case;
                MaxResultsToReturn = maxResultsToReturn;
            }

            public Case Case { get; }
            public uint MaxResultsToReturn { get; }
        }
    }
}