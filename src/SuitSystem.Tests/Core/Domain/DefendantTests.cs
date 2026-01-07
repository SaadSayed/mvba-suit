using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class DefendantTests
	{
		[TestFixture]
		public class When_asked_to_add_a_citation
		{
			private Citation _citation;
			private Defendant _defendant;
			private int _preCallCitationCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_defendant = new Defendant();
			}

			[Test][Retry(2)]
			public void Given_a_citation_that_is_already_in_the_citation_list()
			{
				Test.Given(_defendant)
					.When(Adding_a_citation)
					.With(A_non_null_citation)
					.With(The_citation_already_in_the_citation_list)
					.Should(Not_add_the_citation_to_the_citation_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_citation()
			{
				Test.Given(_defendant)
					.When(Adding_a_citation)
					.With(A_non_null_citation)
					.Should(Add_the_citation_to_the_citation_list)
					.Should(Set_the_defendant_property_on_the_citation_to_the_containing_defendant)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_citation()
			{
				Test.Given(_defendant)
					.When(Adding_a_citation)
					.With(A_null_citation)
					.Should(Not_add_the_citation_to_the_citation_list)
					.Verify();
			}

			private void A_non_null_citation()
			{
				_citation = new Citation
					{
						CitationDate = new DateTime(2010, 6, 12),
						Defendant = _defendant
					};
			}

			private void A_null_citation()
			{
				_citation = null;
			}

			private void Add_the_citation_to_the_citation_list()
			{
				_defendant.CitationHistory.Count.ShouldBeEqualTo(_preCallCitationCount + 1);
			}

			private void Adding_a_citation()
			{
				_preCallCitationCount = _defendant.CitationHistory.Count;
				_defendant.CitationHistory.Add(_citation);
			}

			private void Not_add_the_citation_to_the_citation_list()
			{
				_defendant.CitationHistory.Count.ShouldBeEqualTo(_preCallCitationCount);
			}

			private void Set_the_defendant_property_on_the_citation_to_the_containing_defendant()
			{
				_defendant.CitationHistory.ForEach(x => x.Defendant.ShouldBeSameInstanceAs(_defendant));
			}

			private void The_citation_already_in_the_citation_list()
			{
				_defendant.CitationHistory.Add(_citation);
				_defendant.CitationHistory.Count.ShouldBeEqualTo(1);
			}
		}
	}
}