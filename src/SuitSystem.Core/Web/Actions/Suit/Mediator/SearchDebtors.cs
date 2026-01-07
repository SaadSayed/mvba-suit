using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class SearchDebtors : RequestHandler<SearchDebtors.Request, HashSet<int>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchDebtors(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private HashSet<int> Search(string searchTerms, uint maxResultsToReturn)
        {
            var matchingBankruptcyCaseIds = new HashSet<int>();

            if (!string.IsNullOrEmpty(searchTerms))
            {
                var termSets = _mediator.Send(new ParseSearchTerms.Request(searchTerms, true)).Result;
                foreach (var termSet in termSets)
                {
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var q = session.Query<RavenBankruptcyCase>(nameof(BankruptcyCaseSearchIndex));
                        q = termSet.Aggregate(q, (current, term) => current.Search(x => x.DebtorNamesAndAliases, term, options:SearchOptions.And));

                        var bankruptcyCases = session.GetAllFrom(q, maxResultsToReturn).ToList();

                        var result = SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending.KeepBankruptcyCasesWithMatchingDebtorNamesAndAliases(bankruptcyCases, termSet);
                        result.ForEach(x => matchingBankruptcyCaseIds.Add(x.BankruptcyCaseId));
                    }
                }
            }

            return matchingBankruptcyCaseIds;
        }

        protected override HashSet<int> Handle(Request request)
        {
            return Search(request.SearchTerms, request.MaxResultsToReturn);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<HashSet<int>>
        {
            public Request(string searchTerms, uint maxResultsToReturn)
            {
                SearchTerms = searchTerms;
                MaxResultsToReturn = maxResultsToReturn;
            }

            public string SearchTerms { get; }
            public uint MaxResultsToReturn { get; }
        }
    }
}