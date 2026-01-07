using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class GetDebtorSearchTermsTests
	{
		[TestFixture]
		public class When_asked_to_get_debtor_search_terms
		{
			private GetDebtorSearchTerms _debtorService;
			private BankruptcyCase _case;
			private string _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_debtorService = new GetDebtorSearchTerms();
				_case = new BankruptcyCase
				{
					Id = 1
				};
				_case.Participants.Add(new Participant
				{
					Id = 2,
					Name = "THQ Inc fka",
					ParticipantType = BankruptcyParticipantType.Debtor
				});
				_case.OtherBusinessNames.Add(new AlternateBusinessName
				{
					Id = 2,
					Name = "Sandblast Games, fka Cranky Pants Games"
				});

				_case.OtherBusinessNames.Add(new AlternateBusinessName
				{
					Id = 3,
					Name = "fka Sandblast Games,"
				});
			}

			[Test][Retry(2)]
			public void Should_return_debtors_other_names_and_other_business_names()
			{
				Test.Given(_debtorService)
					.When(Asked_to_get_debtor_search_terms)
					.Should(Return_debtor_terms_by_splitting_names_on_reserved_words)
					.Verify();
			}
			
			private void Return_debtor_terms_by_splitting_names_on_reserved_words()
			{
				var splitResults = _result.Split('\n');
				splitResults.Length.ShouldBeEqualTo(3);
				splitResults.Any(x => x.Contains("fka")).ShouldBeFalse();
			}

			private void Asked_to_get_debtor_search_terms()
			{
				_result = GetDebtorSearchTerms.Get(_case);
			}
		}

	
		[TestFixture]
		public class When_asked_to_get_debtor_search_terms_that_had_reserved_words_in_the_names
		{
			private GetDebtorSearchTerms _debtorService;
			private BankruptcyCase _case;
			private string _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_debtorService = new GetDebtorSearchTerms();
				_case = new BankruptcyCase
				{
					Id = 1
				};
				_case.Participants.Add(new Participant
				{
					Id = 2,
					Name = "THQfka Inc",
					ParticipantType = BankruptcyParticipantType.Debtor
				});
				_case.OtherBusinessNames.Add(new AlternateBusinessName
				{
					Id = 2,
					Name = "Joanne Bernadette Slifka"
				});

				_case.OtherBusinessNames.Add(new AlternateBusinessName
				{
					Id = 3,
					Name = "James A. Klafka"
				});
			}

			[Test][Retry(2)]
			public void Should_return_debtors_other_names_and_other_business_names()
			{
				Test.Given(_debtorService)
					.When(Asked_to_get_debtor_search_terms)
					.Should(Return_debtor_terms_by_splitting_names_on_reserved_words)
					.Verify();
			}
			
			private void Return_debtor_terms_by_splitting_names_on_reserved_words()
			{
				var splitResults = _result.Split('\n');
				splitResults.Length.ShouldBeEqualTo(3);
				splitResults.Any(x => x.Contains("THQfka Inc")).ShouldBeTrue();
				splitResults.Any(x => x.Contains("Joanne Bernadette Slifka")).ShouldBeTrue();
				splitResults.Any(x => x.Contains("James A. Klafka")).ShouldBeTrue();
			}

			private void Asked_to_get_debtor_search_terms()
			{
				_result = GetDebtorSearchTerms.Get(_case);
			}
		}
	}
}