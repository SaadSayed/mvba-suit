using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class SearchForSuitCases : RequestHandler<SearchForSuitCases.Request, IList<int>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SearchForSuitCases(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		protected override IList<int> Handle(Request request)
		{
			return Search(
				request.SearchString,
				request.MaxResultsToReturn);
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<int>>
		{
			public Request([NotNull] string searchString, int maxResultsToReturn)
			{
				SearchString = searchString;
				MaxResultsToReturn = maxResultsToReturn;
			}

			public string SearchString { get; }
			public int MaxResultsToReturn { get; }
		}

		private List<int> Search(string searchString, int maxResultsToReturn)
		{
			var (cases, _) = _mediator.Send(new SearchRavenForSuitCasesByKeywordOrderedByCreateDateDescending.Request(searchString, 0, maxResultsToReturn)).Result;
			var caseIds = cases.Select(x => x.CaseId).ToList();
			return caseIds;
		}
	}
}