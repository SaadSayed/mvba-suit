using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests
{
	[UsedImplicitly]
	public class PartyUpdaterTests
	{
		[TestFixture]
		public class When_asked_to_add_parties_in_a_Tract_to_a_Case : SubcutaneousIntegrationTestBase
		{
			private Case _case;
			private int _expected;
			private AddTractParties _partyUpdater;
			private int _result;
			private Tract _tract;
			private List<Party> _tractParties;
			private Subjurisdiction _subjurisdiction;

			[Test][Retry(2)]
			public void Given_the_Plaintiffs_are_locked_and_multiple_new_Intervenors_are_added__should_return_zero()
			{
				Test.Verify(
					with_a_tract,
					with_tax_records_for_jurisdictions_that_are_not_parties_on_the_case,
					with_multiple_new_intervenors,
					with_locked_plaintiffs,
					with_a_subjurisdiction_that_is_not_a_client,
					when_asked_to_add_new_parties_from_the_tract,
					should_return_zero);
			}

			private void with_a_subjurisdiction_that_is_not_a_client()
			{
				_subjurisdiction.IsClient = false;
			}

			[Test][Retry(2)]
			public void Given_the_Plaintiffs_are_locked_and_multiple_new_Plaintiffs_are_added__should_return_the_number_of_Plaintiffs_that_were_added()
			{
				Test.Verify(
					with_a_tract,
					with_tax_records_for_jurisdictions_that_are_not_parties_on_the_case,
					with_multiple_new_plaintiffs,
					with_locked_plaintiffs,
					when_asked_to_add_new_parties_from_the_tract,
					should_return_the_number_of_Plaintiffs_that_were_added);
			}

			[Test][Retry(2)]
			public void Given_the_Plaintiffs_are_locked_and_new_Plaintiffs_are_not_added__should_return_zero()
			{
				Test.Verify(
					with_a_tract,
					with_locked_plaintiffs,
					when_asked_to_add_new_parties_from_the_tract,
					should_return_zero);
			}

			[Test][Retry(2)]
			public void Given_the_Plaintiffs_are_locked_and_one_new_Intervenor_is_added__should_return_zero()
			{
				Test.Verify(
					with_a_tract,
					with_tax_records_for_jurisdictions_that_are_not_parties_on_the_case,
					with_a_single_new_intervenor,
					with_locked_plaintiffs,
					with_a_subjurisdiction_that_is_not_a_client,
					when_asked_to_add_new_parties_from_the_tract,
					should_return_zero);
			}

			[Test][Retry(2)]
			public void Given_the_Plaintiffs_are_locked_and_one_new_Plaintiff_is_added__should_return_the_number_of_Plaintiffs_that_were_added()
			{
				Test.Verify(
					with_a_tract,
					with_tax_records_for_jurisdictions_that_are_not_parties_on_the_case,
					with_a_single_new_plaintiff,
					with_locked_plaintiffs,
					when_asked_to_add_new_parties_from_the_tract,
					should_return_the_number_of_Plaintiffs_that_were_added);
			}

			[Test][Retry(2)]
			public void Given_the_Plaintiffs_are_not_locked__should_return_zero()
			{
				Test.Verify(
					with_a_tract,
					when_asked_to_add_new_parties_from_the_tract,
					should_return_zero);
			}

			protected override void Before_Each_Test()
			{
				_partyUpdater = IoCUtility.GetInstance<AddTractParties>();
				_tractParties = new List<Party>();
				_case = new Case
					        {
						        Id = 2,
								SuitType = SuitType.Suit
					        };
				_subjurisdiction = new Subjurisdiction
				{
					SubjurisdictionCode = "L1011",
					Jurisdiction = new Jurisdiction
					{
						SubjurisdictionsArePlaintiffs = false,
						PlaintiffLongName = "Foo",
						County = new County
						{
							Id = 3,
							Name = "Test"
						}
					},
					IsClient = true
				};

				_expected = 0;
			}

			private void should_return_the_number_of_Plaintiffs_that_were_added()
			{
				_result.ShouldBeEqualTo(_expected);
			}

			private void should_return_zero()
			{
				_result.ShouldBeEqualTo(0);
			}

			private void when_asked_to_add_new_parties_from_the_tract()
			{
				_result = _partyUpdater.Exec(_tract, _case, Array.Empty<Party>());
			}

			private void with_a_single_new_intervenor()
			{
				_tractParties.Add(new Party
					                  {
						                  PartyType = SuitCaseEntityType.Intervenor,
						                  Name = "Kindle I"
					                  });
			}

			private void with_a_single_new_plaintiff()
			{
				_tractParties.Add(new Party
					                  {
						                  PartyType = SuitCaseEntityType.Plaintiff,
						                  Name = "Kindle P"
					                  });
				_expected = 1;
			}

			private void with_a_tract()
			{
				_tract = new Tract
					         {
						         Case = _case
					         };
			}

			private void with_locked_plaintiffs()
			{
				_tract.Case.FileDate = new DateTime(2010, 7, 28);
				_tract.Case.CauseNumber = "1231";
				_tract.Case.ArePlaintiffsLocked.ShouldBeTrue("change this method such that plaintiffs are locked");
			}

			private void with_multiple_new_intervenors()
			{
				_tractParties.Add(new Party
					                  {
						                  PartyType = SuitCaseEntityType.Intervenor,
						                  Name = "Kindle I"
					                  });
				_tractParties.Add(new Party
					                  {
						                  PartyType = SuitCaseEntityType.Intervenor,
						                  Name = "iPod I"
					                  });
			}

			private void with_multiple_new_plaintiffs()
			{
				_tractParties.Add(new Party
					                  {
						                  PartyType = SuitCaseEntityType.Plaintiff,
						                  Name = "Kindle P"
					                  });
				_tractParties.Add(new Party
					                  {
						                  PartyType = SuitCaseEntityType.Plaintiff,
						                  Name = "iPod P"
					                  });
				_expected = 1;
			}

			private void with_tax_records_for_jurisdictions_that_are_not_parties_on_the_case()
			{
				var tractPropertyAccount = new TractPropertyAccount
					                           {
						                           Tract = _tract
					                           };
				var tractTaxRecord = new TractTaxRecord
					                     {
						                     Subjurisdiction = _subjurisdiction,
																   TractPropertyAccount = tractPropertyAccount
					                     };
				tractPropertyAccount.TractTaxRecords.Add(tractTaxRecord);
				_tract.TractPropertyAccounts.Add(tractPropertyAccount);
			}
		}
	}
}