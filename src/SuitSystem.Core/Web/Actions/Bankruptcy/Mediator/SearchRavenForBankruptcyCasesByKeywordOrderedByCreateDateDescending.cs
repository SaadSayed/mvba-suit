using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Queries;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending : RequestHandler<SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending.Request, Tuple<IList<RavenBankruptcyCase>, int>>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator,
            IRepository repository)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
            _repository = repository;
        }

        private void SearchCaseNumber(string searchString, ICollection<RavenBankruptcyCase> ravenBankruptcyCases, ICollection<int> checkedBankruptcyCaseIds)
        {
            List<RavenBankruptcyCase> result;
            try
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<BankruptcyCaseSearchIndex.BankruptcyCaseSearchFields, BankruptcyCaseSearchIndex>()
                        .Where(x => x.CaseNumber == searchString)
                        .OrderByDescending(x => x.CreateDate)
                        .OfType<RavenBankruptcyCase>();

                    result = session.GetAllFrom(query).ToList();
                }
            }
            catch (Exception exception)
            {
                var subject = "Bankruptcy search term (" + searchString + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
                result = new List<RavenBankruptcyCase>();
            }

            UpdateCaseList(ravenBankruptcyCases, checkedBankruptcyCaseIds, result);
        }

        private void SearchDebtorNamesAndAliases(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenBankruptcyCase> ravenBankruptcyCases, ICollection<int> checkedBankruptcyCaseIds)
        {
            if (termSets.Count == 0)
            {
                return;
            }

            List<RavenBankruptcyCase> bankruptcyCases;
            try
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<BankruptcyCaseSearchIndex.BankruptcyCaseSearchFields, BankruptcyCaseSearchIndex>()
                        .Search(x => x.DebtorNamesAndAliases, searchString, 1, SearchOptions.Or, SearchOperator.And);
                    if (!(alternateSearchString is null))
                    {
                        query = query.Search(x => x.DebtorNamesAndAliases, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
                    }

                    var query2 = query
                        .OrderByDescending(x => x.CreateDate)
                        .OfType<RavenBankruptcyCase>();

                    bankruptcyCases = session.GetAllFrom(query2).ToList();
                }
            }
            catch (Exception exception)
            {
                var subject = "Bankruptcy search term (" + searchString + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
                bankruptcyCases = new List<RavenBankruptcyCase>();
            }

            var termSet = termSets.First();
            var result = KeepBankruptcyCasesWithMatchingDebtorNamesAndAliases(bankruptcyCases, termSet);
            UpdateCaseList(ravenBankruptcyCases, checkedBankruptcyCaseIds, result);
        }

        public static IEnumerable<RavenBankruptcyCase> KeepBankruptcyCasesWithMatchingDebtorNamesAndAliases(IReadOnlyCollection<RavenBankruptcyCase> bankruptcyCases, IEnumerable<string> termSet)
        {
            var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

            var result = bankruptcyCases
                .Where(x => x.OtherBusinessNames
                    .Any(obn => parts.All(p => obn.Name.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)))
                .Concat(bankruptcyCases
                    .Where(x => x.Participants
                        .Where(d => BankruptcyParticipantType.GetFor(d.ParticipantType) == BankruptcyParticipantType.Debtor)
                        .Any(d =>
                            parts.All(p => d.Name.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
                            d.OtherNames.Any(on => parts.All(p => on.Name.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1))
                        )))
                .ToList();
            return result;
        }

        private void SearchNonTrusteeParticipantNames(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenBankruptcyCase> ravenBankruptcyCases, ICollection<int> checkedBankruptcyCaseIds)
        {
            if (termSets.Count == 0)
            {
                return;
            }

            List<RavenBankruptcyCase> bankruptcyCases;
            try
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<BankruptcyCaseSearchIndex.BankruptcyCaseSearchFields, BankruptcyCaseSearchIndex>()
                        .Search(x => x.NonTrusteeParticipantNames, searchString, 1, SearchOptions.Or, SearchOperator.And);
                    if (!(alternateSearchString is null))
                    {
                        query = query.Search(x => x.NonTrusteeParticipantNames, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
                    }

                    var query2 = query
                        .OrderByDescending(x => x.CreateDate)
                        .OfType<RavenBankruptcyCase>();

                    bankruptcyCases = session.GetAllFrom(query2).ToList();
                }
            }
            catch (Exception exception)
            {
                var subject = "Bankruptcy search term (" + searchString + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
                bankruptcyCases = new List<RavenBankruptcyCase>();
            }

            var termSet = termSets.First();

            var result = KeepBankruptcyCasesWithMatchingNonTrusteeParticipantNames(bankruptcyCases, termSet);
            UpdateCaseList(ravenBankruptcyCases, checkedBankruptcyCaseIds, result);
        }

        private static IEnumerable<RavenBankruptcyCase> KeepBankruptcyCasesWithMatchingNonTrusteeParticipantNames(IEnumerable<RavenBankruptcyCase> bankruptcyCases, IEnumerable<string> termSet)
        {
            var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

            var result = bankruptcyCases
                .Where(x => x.Participants
                    .Where(d => BankruptcyParticipantType.GetFor(d.ParticipantType) != BankruptcyParticipantType.Debtor && // already checked Debtor names in SearchDebtorNamesAndAliases
                                BankruptcyParticipantType.GetFor(d.ParticipantType) != BankruptcyParticipantType.Trustee)
                    .Any(d =>
                        parts.All(p => d.Name.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                    ))
                .ToList();
            return result;
        }

        private void SearchTractInfo(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenBankruptcyCase> ravenBankruptcyCases, ICollection<int> checkedBankruptcyCaseIds)
        {
            if (termSets.Count == 0)
            {
                return;
            }

            var termSet = termSets.First();
            var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

            List<RavenBankruptcyCase> result;
            try
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<BankruptcyCaseTractSearchIndex.BankruptcyCaseTractSearchFields, BankruptcyCaseTractSearchIndex>()
                        .Search(x => x.TractAssessedNames, searchString, 1, SearchOptions.Or, SearchOperator.And);
                    if (!(alternateSearchString is null))
                    {
                        query = query.Search(x => x.TractAssessedNames, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
                    }

                    var query2 = query
                        .OfType<RavenBankruptcyCaseTract>();

                    result = session.GetAllFrom(query2)
                        .Where(t =>
                            parts.All(p => t.LegalDescription.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
                            parts.All(p => t.AssessedName.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
                            parts.All(p => !(t.SitusAddress is null) && t.SitusAddress.FormatUsingCommaSeparator().RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                        )
                        .Select(x => x.BankruptcyCaseId)
                        .Distinct()
                        .Where(x => !checkedBankruptcyCaseIds.Contains(x))
                        .Select(x => _mediator.TryGetBankruptcyCaseFromRavenDb(x))
                        // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                        .Where(x => null != x)
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var subject = "Bankruptcy search term (" + searchString + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
                result = new List<RavenBankruptcyCase>();
            }

            UpdateCaseList(ravenBankruptcyCases, checkedBankruptcyCaseIds, result);
        }

        private void UpdateCaseList(ICollection<RavenBankruptcyCase> ravenBankruptcyCases, ICollection<int> checkedBankruptcyCaseIds, IEnumerable<RavenBankruptcyCase> searchResult)
        {
            foreach (var @case in searchResult)
            {
                if (checkedBankruptcyCaseIds.Contains(@case.BankruptcyCaseId))
                {
                    continue;
                }
                checkedBankruptcyCaseIds.Add(@case.BankruptcyCaseId);

                if (!_repository.Exists<BankruptcyCase>(@case.BankruptcyCaseId))
                {
                    // case exists in ravendb but not in sql server, try to remove it from ravendb
                    _mediator.Send(new DeleteBankruptcyCaseFromRavenDb.Request(@case.BankruptcyCaseId)).Wait();
                    continue;
                }

                ravenBankruptcyCases.Add(@case);
            }
        }

        private void SearchTractAccountNumbers(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenBankruptcyCase> ravenBankruptcyCases, ICollection<int> checkedBankruptcyCaseIds)
        {
            if (termSets.Count == 0)
            {
                return;
            }

            var termSet = termSets.First();
            var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

            List<RavenBankruptcyCase> result;
            try
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<BankruptcyCaseTractSearchIndex.BankruptcyCaseTractSearchFields, BankruptcyCaseTractSearchIndex>()
                        .Search(x => x.TractAccountNumbers, searchString, 1, SearchOptions.Or, SearchOperator.And);
                    if (!(alternateSearchString is null))
                    {
                        query = query.Search(x => x.TractAccountNumbers, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
                    }

                    var query2 = query
                        .OfType<RavenBankruptcyCaseTract>();

                    var r1 = session.GetAllFrom(query2).ToList();
                    var r2 = r1
                        .Where(t =>
                            parts.All(p => t.AccountNumber.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
                            parts.All(p => t.AccountNumber.RemoveLeadingAlphaZeroes().RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                        )
                        .ToList();
                    var r3 = r2
                        .Select(x => x.BankruptcyCaseId)
                        .Distinct()
                        .Where(x => !checkedBankruptcyCaseIds.Contains(x))
                        .ToList();
                    var r4 = r3
                        .Select(x => _mediator.TryGetBankruptcyCaseFromRavenDb(x))
                        .ToList();
                    result = r4
                        // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                        .Where(x => null != x)
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var subject = "Bankruptcy search term (" + searchString + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
                result = new List<RavenBankruptcyCase>();
            }

            UpdateCaseList(ravenBankruptcyCases, checkedBankruptcyCaseIds, result);
        }

        private void SearchTractPropertyAccountAccountNumbers(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenBankruptcyCase> ravenBankruptcyCases, ICollection<int> checkedBankruptcyCaseIds)
        {
            if (termSets.Count == 0)
            {
                return;
            }

            var termSet = termSets.First();
            var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

            List<RavenBankruptcyCase> result;
            try
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<BankruptcyCaseTractSearchIndex.BankruptcyCaseTractSearchFields, BankruptcyCaseTractSearchIndex>()
                        .Search(x => x.TractPropertyAccountAccountNumbers, searchString, 1, SearchOptions.Or, SearchOperator.And);
                    if (!(alternateSearchString is null))
                    {
                        query = query.Search(x => x.TractPropertyAccountAccountNumbers, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
                    }

                    var query2 = query
                        .OfType<RavenBankruptcyCaseTract>();

                    result = session.GetAllFrom(query2)
                        .Where(t =>
                            t.PropertyAccounts
                                .Any(tpa =>
                                    parts.All(p => tpa.AccountNumber.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
                                    parts.All(p => tpa.AccountNumber.RemoveLeadingAlphaZeroes().RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                                )
                        )
                        .Select(x => x.BankruptcyCaseId)
                        .Distinct()
                        .Where(x => !checkedBankruptcyCaseIds.Contains(x))
                        .Select(x => _mediator.TryGetBankruptcyCaseFromRavenDb(x))
                        // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                        .Where(x => null != x)
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var subject = "Bankruptcy search term (" + searchString + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
                result = new List<RavenBankruptcyCase>();
            }

            UpdateCaseList(ravenBankruptcyCases, checkedBankruptcyCaseIds, result);
        }

        protected override Tuple<IList<RavenBankruptcyCase>, int> Handle(Request request)
        {
            var searchString = request.Query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Join(" ");
            var searchStringWithoutPunctuationAndStopWords = ParseSearchTerms.RemovePunctuationAndStopWords(searchString);
            string alternateSearchString = null;
            if (searchString != searchStringWithoutPunctuationAndStopWords)
            {
                // this branch exists to support the situation where the case has cause number: 123456C
                // and the user searches for it with: 123,456-C
                alternateSearchString = searchStringWithoutPunctuationAndStopWords;
            }

            var termSets = _mediator.Send(new ParseSearchTerms.Request(searchString)).Result;
            var bankruptcyCases = new List<RavenBankruptcyCase>();
            var checkedBankruptcyCaseIds = bankruptcyCases.Select(x => x.BankruptcyCaseId).ToHashSet();

            SearchCaseNumber(searchString, bankruptcyCases, checkedBankruptcyCaseIds);
            SearchDebtorNamesAndAliases(searchString, alternateSearchString, termSets, bankruptcyCases, checkedBankruptcyCaseIds);
            SearchNonTrusteeParticipantNames(searchString, alternateSearchString, termSets, bankruptcyCases, checkedBankruptcyCaseIds);
            SearchTractInfo(searchString, alternateSearchString, termSets, bankruptcyCases, checkedBankruptcyCaseIds);
            SearchTractAccountNumbers(searchString, alternateSearchString, termSets, bankruptcyCases, checkedBankruptcyCaseIds);
            SearchTractPropertyAccountAccountNumbers(searchString, alternateSearchString, termSets, bankruptcyCases, checkedBankruptcyCaseIds);

            var toReturn = bankruptcyCases
                .Skip(request.NumberOfResultsToSkip)
                .Take(request.MaxResultsToReturn)
                .ToList();
            return new Tuple<IList<RavenBankruptcyCase>, int>(toReturn, bankruptcyCases.Count);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<RavenBankruptcyCase>, int>>
        {
            public Request(string query, int numberOfResultsToSkip, int maxResultsToReturn)
            {
                Query = query;
                NumberOfResultsToSkip = numberOfResultsToSkip;
                MaxResultsToReturn = maxResultsToReturn;
            }

            public string Query { get; }
            public int NumberOfResultsToSkip { get; }
            public int MaxResultsToReturn { get; }
        }
    }
}