using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[TestFixture]
	public class SearchCitationTests
	{
		private RavenSuitDefendantCitation _citation;
		private AdvancedSuitCaseSearchQueryModel _queryModel;
		private bool _matches;

		[SetUp]
		public void Before_Each_Test()
		{
			_citation = new RavenSuitDefendantCitation
			{
				Outcome = ServiceOutcomeType.Served
			};
			_queryModel = new AdvancedSuitCaseSearchQueryModel();
		}

		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date_between_requested_CreateDateFrom_and_CreateDateTo__should_return_true()
		{
			_citation.CitationDate = new DateTime(2020, 2, 1);

			_queryModel.CreateDateFrom = new DateTime(2020, 1, 1);
			_queryModel.CreateDateTo = new DateTime(2020, 3, 1);
            Debug.Assert(_citation.Outcome != null, "_citation.Outcome != null");
            _queryModel.Outcomes.Add(_citation.Outcome.Key);


			_matches = GetResult();
			_matches.ShouldBeTrue();
		}

		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date_before_requested_CreateDateFrom__should_return_false()
		{
			_citation.CitationDate = new DateTime(2019, 2, 1);

			_queryModel.CreateDateFrom = new DateTime(2020, 1, 1);
            Debug.Assert(_citation.Outcome != null, "_citation.Outcome != null");
            _queryModel.Outcomes.Add(_citation.Outcome.Key);


			_matches = GetResult();
			_matches.ShouldBeFalse();
		}
		
		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date_after_requested_CreateDateFrom_and_CreateDateTo_is_null__should_return_true()
		{
			_citation.CitationDate = new DateTime(2020, 2, 1);

			_queryModel.CreateDateFrom = new DateTime(2020, 1, 1);
            Debug.Assert(_citation.Outcome != null, "_citation.Outcome != null");

            _queryModel.Outcomes.Add(_citation.Outcome.Key);


			_matches = GetResult();
			_matches.ShouldBeTrue();
		}

		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date_before_requested_CreateDateTo_and_CreateDateFrom_is_null__should_return_true()
		{
			_citation.CitationDate = new DateTime(2020, 2, 1);

			_queryModel.CreateDateTo = new DateTime(2020, 3, 1);
            Debug.Assert(_citation.Outcome != null, "_citation.Outcome != null");
            _queryModel.Outcomes.Add(_citation.Outcome.Key);

			_matches = GetResult();
			_matches.ShouldBeTrue();
		}

		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date_after_requested_CreateDateTo__should_return_false()
		{
			_citation.CitationDate = new DateTime(2020, 3, 1);

			_queryModel.CreateDateTo = new DateTime(2020, 2, 1);
            Debug.Assert(_citation.Outcome != null, "_citation.Outcome != null");

            _queryModel.Outcomes.Add(_citation.Outcome.Key);

			_matches = GetResult();
			_matches.ShouldBeFalse();
		}

		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date__and_both_CreateDateFrom_and_CreateDateTo_are_null__should_return_true()
		{
			_citation.CitationDate = new DateTime(2020, 2, 1);
            Debug.Assert(_citation.Outcome != null, "_citation.Outcome != null");
            _queryModel.Outcomes.Add(_citation.Outcome.Key);

			_matches = GetResult();
			_matches.ShouldBeTrue();
		}

		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date__and_requested_outcomes_does_not_contain_the_citation_outcome__should_return_true()
		{
			_citation.CitationDate = new DateTime(2020, 2, 1);
			_queryModel.Outcomes.AddRange(ServiceOutcomeType.GetAll().Where(x=>x != _citation.Outcome).Select(x=>x.Key));

			_matches = GetResult();
			_matches.ShouldBeTrue();
		}

		[Test][Retry(2)]
		public void Given_a_citation_with_citation_date__and_requested_outcomes_is_empty__should_return_true()
		{
			_citation.CitationDate = new DateTime(2020, 2, 1);

			_matches = GetResult();
			_matches.ShouldBeTrue();
		}

		private bool GetResult()
		{
			return SearchSuitCaseDefendantCitations.CitationMatches(_queryModel.CreateDateFrom, _queryModel.CreateDateTo, _queryModel.Outcomes, _citation);
		}
	}
}