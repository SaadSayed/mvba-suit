using System.Collections.Generic;
using System.Diagnostics;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[UsedImplicitly]
	public class GetTitleResearchFeeTests
	{
		[TestFixture]
		public class When_asked_to_Set_Case_fees
		{
			private GetSuitCaseTractTitleResearchFee _handler;
			private Jurisdiction _jurisdiction;
			private List<Tract> _tracts;
			private CaseFee _caseFee;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<GetSuitCaseTractTitleResearchFee>();
				_handler = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_the_tracts_with_one_jurisdiction()
			{
				Test.Given(_handler)
					.When(Asked_to_set_abstract_fee)
					.With(Tracts_with_Tract_property_accounts_from_one_jurisdiction)
					.Should(set_case_with_case_fees_with_highest_abstract_fees_of_all_the_jurisdiction)
					.Verify();
			}

			private void Set_the_title_research_fee_to_zero()
			{
				_caseFee.Amount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_the_tracts_with_one_jurisdiction_that_has_no_abstract_fees()
			{
				Test.Given(_handler)
					.When(Asked_to_set_abstract_fee)
					.With(Tracts_with_Tract_property_accounts_from_one_jurisdiction_that_has_no_abstract_fees)
					.Should(Set_the_title_research_fee_to_zero)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the_tracts_with_two_jurisdictions()
			{
				Test.Given(_handler)
					.When(Asked_to_set_abstract_fee)
					.With(Tracts_with_Tract_property_accounts_from_two_jurisdictions)
					.Should(set_case_with_case_fees_with_highest_abstract_fees_of_all_the_jurisdiction)
					.Verify();
			}

			private void Asked_to_set_abstract_fee()
			{
				_caseFee = GetSuitCaseTractTitleResearchFee.Exec(_tracts);
			}

			private void Tracts_with_Tract_property_accounts_from_one_jurisdiction()
			{
				var tract = NewTestObject.Tract();
				_jurisdiction = NewTestObject.Jurisdiction(x => x.TitleResearchFee = 12.0m);
				var tractPropertyAccount = NewTestObject.TractPropertyAccount(x => x.Jurisdiction = _jurisdiction);
				tract.TractPropertyAccounts.Add(tractPropertyAccount);
				_tracts = new List<Tract>
					{
						tract
					};
			}

			private void Tracts_with_Tract_property_accounts_from_one_jurisdiction_that_has_no_abstract_fees()
			{
				var tract = NewTestObject.Tract();
				_jurisdiction = NewTestObject.Jurisdiction(x => x.TitleResearchFee = 0m);
				var tractPropertyAccount = NewTestObject.TractPropertyAccount(x => x.Jurisdiction = _jurisdiction);
				tract.TractPropertyAccounts.Add(tractPropertyAccount);
				_tracts = new List<Tract>
					{
						tract
					};
			}

			private void Tracts_with_Tract_property_accounts_from_two_jurisdictions()
			{
				var tract = NewTestObject.Tract();

				_jurisdiction = NewTestObject.Jurisdiction(x => x.TitleResearchFee = 12.0m);
				var tractPropertyAccount1 = NewTestObject.TractPropertyAccount(x => x.Jurisdiction = _jurisdiction);
				tract.TractPropertyAccounts.Add(tractPropertyAccount1);
				var jurisdiction = NewTestObject.Jurisdiction(x => x.TitleResearchFee = 10.0m);
				var tractPropertyAccount2 = NewTestObject.TractPropertyAccount(x => x.Jurisdiction = jurisdiction);
				tract.TractPropertyAccounts.Add(tractPropertyAccount2);

				_tracts = new List<Tract>
					{
						tract
					};
			}

			private void set_case_with_case_fees_with_highest_abstract_fees_of_all_the_jurisdiction()
            {
                Debug.Assert(!(_jurisdiction.TitleResearchFee is null));
                _caseFee.Amount.ShouldBeEqualTo(_jurisdiction.TitleResearchFee.Value);
            }
		}
	}
}