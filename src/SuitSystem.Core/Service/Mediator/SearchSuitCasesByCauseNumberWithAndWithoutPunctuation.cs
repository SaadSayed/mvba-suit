using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class SearchSuitCasesByCauseNumberWithAndWithoutPunctuation : RequestHandler<SearchSuitCasesByCauseNumberWithAndWithoutPunctuation.Request, IList<RavenSuitCase>>
	{
		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
		private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
		public SearchSuitCasesByCauseNumberWithAndWithoutPunctuation(
			IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

		private IEnumerable<RavenSuitCase> SearchCauseNumber(Request request, string searchString)
		{
			List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
						.Where(x => x.CauseNumber == searchString)
						.OrderByDescending(x => x.CreateDate_DateOnly)
						.Skip(request.NumberOfResultsToSkip)
						.Take(request.MaxResultsToReturn)
						.OfType<RavenSuitCase>();

					suitCases = session.GetAllFrom(query).ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}

            return suitCases;
		}

		private IEnumerable<RavenSuitCase> SearchCauseNumberWithoutPunctuation(Request request, string searchString)
		{
			var searchStringWithoutPunctuation = new string(searchString.Where(char.IsLetterOrDigit).ToArray());
			List<RavenSuitCase> suitCases;
			try
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
						.Where(x => x.CauseNumberWithoutPunctuation == searchStringWithoutPunctuation)
						.OrderByDescending(x => x.CreateDate_DateOnly)
						.Skip(request.NumberOfResultsToSkip)
						.Take(request.MaxResultsToReturn)
						.OfType<RavenSuitCase>();

					suitCases = session.GetAllFrom(query).ToList();
				}
			}
			catch (Exception exception)
			{
				var subject = "Suit search term (" + searchString + ") threw an exception";
				aeridyAndDeveloperLogger.Error(subject, exception);
				suitCases = new List<RavenSuitCase>();
			}

            return suitCases;
		}

		protected override IList<RavenSuitCase> Handle(Request request)
		{
			var suitCases = SearchCauseNumber(request, request.CauseNumber)
					.Concat(SearchCauseNumberWithoutPunctuation(request, request.CauseNumber))
					.GroupBy(x=>x.Id)
					.Select(x=>x.First())
					.OrderByDescending(x => x.CreateDate_DateOnly)
					.ToList()
                ;
            _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(suitCases)).Wait();
            return suitCases;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<RavenSuitCase>>
        {
            public Request(string causeNumber, int numberOfResultsToSkip, int maxResultsToReturn)
            {
                NumberOfResultsToSkip = numberOfResultsToSkip;
                MaxResultsToReturn = maxResultsToReturn;
                CauseNumber = causeNumber;
            }

            public int NumberOfResultsToSkip { get; }
            public int MaxResultsToReturn { get; }
            public string CauseNumber { get; }
        }
    }
}