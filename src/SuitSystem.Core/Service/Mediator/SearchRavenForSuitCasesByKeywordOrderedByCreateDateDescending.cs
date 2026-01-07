using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Queries;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class SearchRavenForSuitCasesByKeywordOrderedByCreateDateDescending : RequestHandler<SearchRavenForSuitCasesByKeywordOrderedByCreateDateDescending.Request, Tuple<IList<RavenSuitCase>,int>>
	{
		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
		public SearchRavenForSuitCasesByKeywordOrderedByCreateDateDescending(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
        }

		private void SearchControlNumber(string searchString, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
						.Where(x => x.ControlNumber == searchString)
						.OfType<RavenSuitCase>();

					suitCases = session.GetAllFrom(query)
						.Where(x => !suitCaseIds.Contains(x.CaseId))
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}

            UpdateCaseList(ravenSuitCases, suitCaseIds, suitCases);
		}

		private void SearchCauseListControlNumber(string searchString, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
						.Where(x => x.CauseListControlNumber == searchString)
						.OfType<RavenSuitCase>();

					suitCases = session.GetAllFrom(query)
						.Where(x => !suitCaseIds.Contains(x.CaseId))
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}
            UpdateCaseList(ravenSuitCases, suitCaseIds, suitCases);
		}

		private void SearchCauseNumber(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
            if (termSets.Count == 0)
            {
                return;
            }
            var termSet = termSets.First();
            var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

            List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
                    var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
                        .Search(x => x.CauseNumber, searchString, @operator: SearchOperator.And);

                    if (!(alternateSearchString is null))
                    {
                        query = query.Search(x => x.CauseNumber, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
                    }
                    var query2 = query
                        .OfType<RavenSuitCase>();

                    var cases = session.GetAllFrom(query2).ToList();
                    suitCases = cases
                        .Where(d =>
                            parts.All(p => d.CauseNumber.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                        )
                        .Distinct()
                        .Where(x => !suitCaseIds.Contains(x.CaseId))
                        .ToList();
                }
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}
            UpdateCaseList(ravenSuitCases, suitCaseIds, suitCases);
			

			try
            {
                searchString = new string(searchString.Where(char.IsLetterOrDigit).ToArray());
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
						.Where(x => x.CauseNumberWithoutPunctuation == searchString)
						.OfType<RavenSuitCase>();

					suitCases = session.GetAllFrom(query)
						.Where(x => !suitCaseIds.Contains(x.CaseId))
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}
            UpdateCaseList(ravenSuitCases, suitCaseIds, suitCases);
		}

		private static void UpdateCaseList(ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds, IEnumerable<RavenSuitCase> searchResult)
		{
            foreach (var @case in searchResult)
			{
				if (suitCaseIds.Contains(@case.CaseId))
				{
					continue;
				}
				ravenSuitCases.Add(@case);
				suitCaseIds.Add(@case.CaseId);
			}
		}

		private void SearchDefendantNamesAndAliases(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			if (termSets.Count == 0)
			{
				return;
			}
			var termSet = termSets.First();
			var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

			List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseDefendantSearchIndex.SuitCaseDefendantSearchFields, SuitCaseDefendantSearchIndex>()
						.Search(x=>x.DefendantNamesAndAliases, searchString, 1, SearchOptions.Or, SearchOperator.And);
					if (!(alternateSearchString is null))
					{
						query = query.Search(x => x.DefendantNamesAndAliases, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
					}
					var query2 = query
						.OfType<RavenSuitCaseDefendant>();
					
					suitCases = session.GetAllFrom(query2)
						.Where(d =>
							parts.All(p => d.Name.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
							parts.All(p => d.Information.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
							parts.All(p => d.Alias.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
						)
						.Select(x => x.SuitCaseId)
						.Distinct()
						.Where(x => !suitCaseIds.Contains(x))
						.Select(x => _mediator.TryGetSuitCaseFromRavenDb(x))
						// ReSharper disable once ConditionIsAlwaysTrueOrFalse
						.Where(x => null != x)
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}

			UpdateCaseList(ravenSuitCases, suitCaseIds, suitCases);
		}

		private void SearchDefendantStyling(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			if (termSets.Count == 0)
			{
				return;
			}

			List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
						.Search(x => x.DefendantStyling, searchString, @operator:SearchOperator.And);

					if (!(alternateSearchString is null))
					{
						query = query.Search(x => x.DefendantStyling, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
					}
					var query2 = query
						.OfType<RavenSuitCase>();
					
					suitCases = session.GetAllFrom(query2)
						.Where(x => !suitCaseIds.Contains(x.CaseId))
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}

			var termSet = termSets.First();
			var result = KeepSuitCasesWithMatchingDefendantStyling(suitCases, termSet);
            UpdateCaseList(ravenSuitCases, suitCaseIds, result);
		}

		private static IEnumerable<RavenSuitCase> KeepSuitCasesWithMatchingDefendantStyling(IEnumerable<RavenSuitCase> suitCases, IEnumerable<string> termSet)
		{
			var parts = termSet.Select(x=>x.RemoveSymbols()).ToList();

			var result = suitCases
				.Where(x => parts.All(y => x.DefendantStyling.RemoveSymbols().IndexOf(y, StringComparison.CurrentCultureIgnoreCase) != -1))
				.ToList();
			return result;
		}

		private void SearchPlaintiffStyling(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			if (termSets.Count == 0)
			{
				return;
			}
			List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
						.Search(x => x.PlaintiffStyling, searchString, 1, SearchOptions.Or, SearchOperator.And);
					if (!(alternateSearchString is null))
					{
						query = query.Search(x => x.PlaintiffStyling, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
					}
					var query2 = query
						.OfType<RavenSuitCase>();

					suitCases = session.GetAllFrom(query2)
						.Where(x => !suitCaseIds.Contains(x.CaseId))
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}

			var termSet = termSets.First();
			var result = KeepSuitCasesWithMatchingPlaintiffStyling(suitCases, termSet);
            UpdateCaseList(ravenSuitCases, suitCaseIds, result);
		}

		private static IEnumerable<RavenSuitCase> KeepSuitCasesWithMatchingPlaintiffStyling(IEnumerable<RavenSuitCase> suitCases, IEnumerable<string> termSet)
		{
			var parts = termSet.Select(x=>x.RemoveSymbols()).ToList();

			var result = suitCases
				.Where(x => parts.All(y => x.PlaintiffStyling.RemoveSymbols().IndexOf(y, StringComparison.CurrentCultureIgnoreCase) != -1))
				.ToList();
			return result;
		}

		private void SearchTractInfo(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			if (termSets.Count == 0)
			{
				return;
			}
			var termSet = termSets.First();
			var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

			List<RavenSuitCase> result;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseTractSearchIndex.SuitCaseTractSearchFields, SuitCaseTractSearchIndex>()
						.Search(x => x.TractAssessedNames, searchString, 1, SearchOptions.Or, SearchOperator.And);
					if (!(alternateSearchString is null))
					{
						query = query.Search(x => x.TractAssessedNames, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
					}
					var query2 = query
						.OfType<RavenSuitCaseTract>();

					result = session.GetAllFrom(query2)
						.Where(t =>
							parts.All(p => t.LegalDescription.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
							parts.All(p => t.AssessedName.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
							parts.All(p => t.DeedReference.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
							parts.All(p => !(t.SitusAddress is null) && t.SitusAddress.FormatUsingCommaSeparator().RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
						)
						.Select(x => x.SuitCaseId)
						.Distinct()
						.Where(x => !suitCaseIds.Contains(x))
						.Select(x => _mediator.TryGetSuitCaseFromRavenDb(x))
						// ReSharper disable once ConditionIsAlwaysTrueOrFalse
						.Where(x=>null != x)
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				result = new List<RavenSuitCase>();
			}

			UpdateCaseList(ravenSuitCases, suitCaseIds, result);
		}

		private void SearchTractAccountNumbers(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			if (termSets.Count == 0)
			{
				return;
			}
			var termSet = termSets.First();
			var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

			List<RavenSuitCase> result;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseTractSearchIndex.SuitCaseTractSearchFields, SuitCaseTractSearchIndex>()
						.Search(x => x.TractAccountNumbers, searchString, 1, SearchOptions.Or, SearchOperator.And);
					if (!(alternateSearchString is null))
					{
						query = query.Search(x => x.TractAccountNumbers, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
					}

					var query2 = query
						.OfType<RavenSuitCaseTract>();

					result = session.GetAllFrom(query2)
						.Where(t =>
							parts.All(p => t.AccountNumber.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
							parts.All(p => t.AccountNumber.RemoveLeadingAlphaZeroes().RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
						)
						.Select(x => x.SuitCaseId)
						.Distinct()
						.Where(x => !suitCaseIds.Contains(x))
						.Select(x => _mediator.TryGetSuitCaseFromRavenDb(x))
						// ReSharper disable once ConditionIsAlwaysTrueOrFalse
						.Where(x => null != x)
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search terms (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				result = new List<RavenSuitCase>();
			}

			UpdateCaseList(ravenSuitCases, suitCaseIds, result);
		}

		private void SearchTractPropertyAccountAccountNumbers(string searchString, string alternateSearchString, IReadOnlyCollection<string[]> termSets, ICollection<RavenSuitCase> ravenSuitCases, ICollection<int> suitCaseIds)
		{
			if (termSets.Count == 0)
			{
				return;
			}
			var termSet = termSets.First();
			var parts = termSet.Select(x => x.RemoveSymbols()).ToList();

			List<RavenSuitCase> result;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseTractSearchIndex.SuitCaseTractSearchFields, SuitCaseTractSearchIndex>()
						.Search(x => x.TractPropertyAccountAccountNumbers, searchString, 1, SearchOptions.Or, SearchOperator.And);
					if (!(alternateSearchString is null))
					{
						query = query.Search(x => x.TractPropertyAccountAccountNumbers, alternateSearchString, 1, SearchOptions.Or, SearchOperator.And);
					}
					var query2 = query
						.OfType<RavenSuitCaseTract>();

					result = session.GetAllFrom(query2)
						.Where(t =>
							t.PropertyAccounts
							.Any(tpa =>
								parts.All(p => tpa.AccountNumber.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1) ||
								parts.All(p => tpa.AccountNumber.RemoveLeadingAlphaZeroes().RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
							)
						)
						.Select(x => x.SuitCaseId)
						.Distinct()
						.Where(x => !suitCaseIds.Contains(x))
						.Select(x => _mediator.TryGetSuitCaseFromRavenDb(x))
						// ReSharper disable once ConditionIsAlwaysTrueOrFalse
						.Where(x => null != x)
						.ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				result = new List<RavenSuitCase>();
			}

			UpdateCaseList(ravenSuitCases, suitCaseIds, result);
        }

        protected override Tuple<IList<RavenSuitCase>, int> Handle(Request request)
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


            var suitCases = _mediator.Send(new SearchSuitCasesByCauseNumberWithAndWithoutPunctuation.Request(searchString, 0, int.MaxValue)).Result;
            var suitCaseIds = suitCases.Select(x => x.CaseId).ToHashSet();

            SearchControlNumber(searchString, suitCases, suitCaseIds);
            SearchCauseNumber(searchString, alternateSearchString, termSets, suitCases, suitCaseIds);
            SearchCauseListControlNumber(searchString, suitCases, suitCaseIds);
            SearchDefendantNamesAndAliases(searchString, alternateSearchString, termSets, suitCases, suitCaseIds);
            SearchDefendantStyling(searchString, alternateSearchString, termSets, suitCases, suitCaseIds);
            SearchPlaintiffStyling(searchString, alternateSearchString, termSets, suitCases, suitCaseIds);
            SearchTractInfo(searchString, alternateSearchString, termSets, suitCases, suitCaseIds);
            SearchTractAccountNumbers(searchString, alternateSearchString, termSets, suitCases, suitCaseIds);
            SearchTractPropertyAccountAccountNumbers(searchString, alternateSearchString, termSets, suitCases, suitCaseIds);

            _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(suitCases)).Wait();

            var toReturn = suitCases
                .OrderByDescending(x => x.CreateDate_DateOnly)
                .Skip(request.NumberOfResultsToSkip)
                .Take(request.MaxResultsToReturn)
                .ToList();

            return new Tuple<IList<RavenSuitCase>, int>(toReturn, suitCases.Count);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<RavenSuitCase>, int>>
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