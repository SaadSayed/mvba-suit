using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitsByDefendantNames : RequestHandler<GetSuitsByDefendantNames.Request, HashSet<int>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitsByDefendantNames(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private HashSet<int> Search([CanBeNull] string searchTerms, uint maxResultsToReturn)
        {
            var matchingCaseIds = new HashSet<int>();

            if (string.IsNullOrEmpty(searchTerms))
            {
                return matchingCaseIds;
            }

            var termSets = _mediator.Send(new ParseSearchTerms.Request(searchTerms, true)).Result;
            foreach (var termSet in termSets)
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<RavenSuitCaseDefendant>(nameof(SuitCaseDefendantSearchIndex));
                    query = termSet.Aggregate(query, (current, term) => current.Search(x => x.DefendantNamesAndAliases, term, options:SearchOptions.And));

                    var defendants = session.GetAllFrom(query, maxResultsToReturn).ToList();

                    var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

                    var result = defendants.Where(d =>
                            parts.All(p => d.Name.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
                            parts.All(p => d.Alias.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                        )
                        .ToList();

                    result.ForEach(x => matchingCaseIds.Add(x.SuitCaseId));
                }
            }

            return matchingCaseIds;
        }

        protected override HashSet<int> Handle(Request request)
        {
            return Search(request.SearchTerms, request.MaxResultsToReturn);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<HashSet<int>>
        {
            public Request([CanBeNull] string searchTerms, uint maxResultsToReturn = int.MaxValue)
            {
                SearchTerms = searchTerms;
                MaxResultsToReturn = maxResultsToReturn;
            }

            [CanBeNull]
            public string SearchTerms { get; }
            public uint MaxResultsToReturn { get; }
        }
    }
}