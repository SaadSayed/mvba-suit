using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class CollectingForListBuilderTests
	{
		[TestFixture]
		public class When_asked_to_build_the__collecting_for__list_for_a_Bankruptcy_Claimant : IntegrationTestBase
		{
			private readonly List<Subjurisdiction> _subjurisdictions = new List<Subjurisdiction>();
			private Claimant _claimant;
			private County _county;
			private Jurisdiction _jurisdiction;
			private string _jurisdictionPlaintiffLongName;
			private CollectingForList _result;

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_not_self_collecting_and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_subjurisdiction_which_is_not_self_collecting
					);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_not_self_collecting_and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_self_collecting()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_that_are_not_self_collecting_and_their_suit_name_is_different_from_the_jurisdiction_suit_name_with_processing_sequences_2_and_1()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_has_sequence_2,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_1,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_2_subjurisdictions_neither_is_self_collecting
					);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_where_the_first_is_self_collecting_and_the_second_is_not_self_collecting_and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_for_other
					);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_where_the_first_is_self_collecting_and_the_second_is_not_self_collecting_and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_3_Subjurisdictions_where_none_are_self_collecting_and_first_and_third_subjurisdictions_have_same_suit_name_with_processing_sequences_1_2_3()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_has_sequence_1,
					that_is_not_self_collecting,
					that_has_SuitName__County_of_Henderson_Texas,
					with_a_Subjurisdiction,
					that_has_sequence_2,
					that_is_not_self_collecting,
					that_has_SuitName__Athens_Independent_School_District,
					with_a_Subjurisdiction,
					that_has_sequence_3,
					that_is_not_self_collecting,
					that_has_SuitName__County_of_Henderson_Texas,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_2_subjurisdiction_with__DisplayOrder__1_2
					);
			}

			[Test][Retry(2)]
			public void Given_3_Subjurisdictions_where_none_are_self_collecting_and_the_first_and_third_suit_name_is_different_from_the_jurisdiction_suit_name_and_the_second_suit_name_is_the_same_as_the_jurisdiction_suit_name_with_processing_sequences_2_3_1()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_has_sequence_2,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_3,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_1,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_3_subjurisdiction_with_2nd_is_self_collecting
					);
			}

			[Test][Retry(2)]
			public void Given_a_Plaintiff_that_has_no_Tracts()
			{
				Test.Verify(
					with_a_Plaintiff_that_has_no_Tracts,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			protected override void Before_Each_Test()
			{
				_result = null;
				_jurisdictionPlaintiffLongName = "Henderson 1";
				_jurisdiction = new Jurisdiction
					                {
						                PlaintiffLongName = _jurisdictionPlaintiffLongName,
						                SubjurisdictionsArePlaintiffs = false,
						                County = _county
					                };
				_claimant = new Claimant
					            {
						            Jurisdiction = _jurisdiction,
						            BankruptcyCase = new BankruptcyCase()
					            };

				_county = new County
					          {
						          Name = "Williamson"
					          };

				_subjurisdictions.Clear();
			}

			private Subjurisdiction CurrentSubjurisdiction => _subjurisdictions.Last();

			public void and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = "District " + (1 + _subjurisdictions.Count);
			}

			public void and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = _jurisdiction.PlaintiffLongName;
			}

			private void should_return__jurisdiction_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				// _result.Subjurisdictions.Count.ShouldBeEqualTo(0);
			}

			private void should_return__jurisdiction_suit_name_and_2_subjurisdiction_with__DisplayOrder__1_2()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.First().DisplayOrderNumber.ShouldBeEqualTo(1);
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().DisplayOrderNumber.ShouldBeEqualTo(2);
			}

			private void should_return__jurisdiction_suit_name_and_2_subjurisdictions_neither_is_self_collecting()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_and_3_subjurisdiction_with_2nd_is_self_collecting()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				var subjurisdiction3SuitName = orderedSubjurisdictions.Skip(2).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
				orderedReturnSubjurisdictions.Skip(2).First().IsSelfCollecting.ShouldBeTrue();
				orderedReturnSubjurisdictions.Skip(2).First().Name.ShouldBeEqualTo(subjurisdiction3SuitName);
			}

			private void should_return__jurisdiction_suit_name_and_for_other()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeTrue();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_and_subjurisdiction_which_is_not_self_collecting()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
			}

			private void that_has_SuitName__Athens_Independent_School_District()
			{
				_subjurisdictions.Last().SuitName = "Athens Independent School District";
			}

			private void that_has_SuitName__County_of_Henderson_Texas()
			{
				_subjurisdictions.Last().SuitName = "County of Henderson, Texas";
			}

			private void that_has_sequence_1()
			{
				_subjurisdictions.Last().DisplayOrderNumber = 1;
			}

			private void that_has_sequence_2()
			{
				_subjurisdictions.Last().DisplayOrderNumber = 2;
			}

			private void that_has_sequence_3()
			{
				_subjurisdictions.Last().DisplayOrderNumber = 3;
			}

			public void that_is_not_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = false;
			}

			public void that_is_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = true;
			}

			private void when_asked_to_build_the__collecting_for__list()
			{
				_result = BuildCollectingForList.BuildFor(_claimant);
			}

			private void with_a_Plaintiff_that_has_no_Tracts()
			{
				with_a_Subjurisdiction();
				_claimant.BankruptcyCase.BankruptcyTracts.Clear();
			}

			private void with_a_Subjurisdiction()
			{
				var subjurisdiction = new Subjurisdiction
					                      {
						                      Jurisdiction = _jurisdiction
					                      };

				var tractTaxRecord = NewTestObject.BankruptcyTaxRecord(
					x => x.Subjurisdiction = subjurisdiction
					);
				var tractPropertyAccount = NewTestObject.BankruptcyPropertyAccount(
					x => x.BankruptcyTaxRecords.Add(tractTaxRecord)
					);
				var tract = NewTestObject.BankruptcyTract(
					x => x.BankruptcyPropertyAccounts.Add(tractPropertyAccount)
					);
				var countBefore = _claimant.BankruptcyCase.BankruptcyTracts.Count;
				_claimant.BankruptcyCase.BankruptcyTracts.Add(tract);
				_claimant.BankruptcyCase.BankruptcyTracts.Count.ShouldBeEqualTo(1 + countBefore);

				_subjurisdictions.Add(subjurisdiction);
			}
		}

		[TestFixture]
		public class When_asked_to_build_the__collecting_for__list_for_a_Case_Party : IntegrationTestBase
		{
			private readonly List<Subjurisdiction> _subjurisdictions = new List<Subjurisdiction>();
			private BuildCollectingForList _collectingForListBuilder;
			private County _county;
			private Party _intervenor;
			private Jurisdiction _jurisdiction;
			private string _jurisdictionPlaintiffLongName;
			private Party _plaintiff;
			private CollectingForList _result;

			[Test][Retry(2)]
			public void Given_1_Intervenor_and__subjurisdictions_are_plaintiffs__is_true_and_its_suit_name_is_different_from_the_party_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with__subjurisdictions_are_plaintiffs__set_to_true,
					when_asked_to_build_the__collecting_for__list,
					when_asked_to_build_the__collecting_for__list_with_intervenor,
					should_return__intervenor_name
					);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and__subjurisdictions_are_plaintiffs__is_true_and_its_suit_name_is_different_from_the_party_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with__subjurisdictions_are_plaintiffs__set_to_true,
					when_asked_to_build_the__collecting_for__list,
					should_return__subjurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_not_self_collecting_and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_subjurisdiction_which_is_not_self_collecting
					);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_not_self_collecting_and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_self_collecting()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_that_are_not_self_collecting_and_their_suit_name_is_different_from_the_jurisdiction_suit_name_with_processing_sequences_2_and_1()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_has_sequence_2,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_1,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_2_subjurisdictions_neither_is_self_collecting
					);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_where_the_first_is_self_collecting_and_the_second_is_not_self_collecting_and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_for_other
					);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_where_the_first_is_self_collecting_and_the_second_is_not_self_collecting_and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_3_Subjurisdictions_where_none_are_self_collecting_and_first_and_third_subjurisdictions_have_same_suit_name_with_processing_sequences_1_2_3()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_has_sequence_1,
					that_is_not_self_collecting,
					that_has_SuitName__County_of_Henderson_Texas,
					with_a_Subjurisdiction,
					that_has_sequence_2,
					that_is_not_self_collecting,
					that_has_SuitName__Athens_Independent_School_District,
					with_a_Subjurisdiction,
					that_has_sequence_3,
					that_is_not_self_collecting,
					that_has_SuitName__County_of_Henderson_Texas,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_2_subjurisdiction_with__DisplayOrder__1_2
					);
			}

			[Test][Retry(2)]
			public void Given_3_Subjurisdictions_where_none_are_self_collecting_and_the_first_and_third_suit_name_is_different_from_the_jurisdiction_suit_name_and_the_second_suit_name_is_the_same_as_the_jurisdiction_suit_name_with_processing_sequences_2_3_1()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_has_sequence_2,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_3,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_1,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name_and_3_subjurisdiction_with_2nd_is_self_collecting
					);
			}

			[Test][Retry(2)]
			public void Given_3_Subjurisdictions_where_the_first_is_self_collecting_and_the_second_and_third_are_not_self_collecting_and_the_thirds_suit_name_is_the_same_as_the_self_collecting_one()
			{
				Test.Verify(
					with_Jurisdiction_LongPlaintiffName__County_of_Henderson,
					with_Party_name_matching_the_Jurisdiction_LongPlaintiffName,
					with_a_Subjurisdiction,
					that_is_self_collecting,
					that_has_sequence_1,
					that_has_SuitName__County_of_Henderson_Texas,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					that_has_sequence_2,
					that_has_SuitName__Athens_Independent_School_District,
					with_a_Subjurisdiction,
					that_has_sequence_3,
					that_is_not_self_collecting,
					that_has_SuitName__County_of_Henderson,
					when_asked_to_build_the__collecting_for__list,
					should_return__County_of_Henderson_self_collecting_and_Athens_Independent_School_District
					);
			}

			[Test][Retry(2)]
			public void Given_a_Plaintiff_that_has_no_Tracts()
			{
				Test.Verify(
					with_a_Plaintiff_that_has_no_Tracts,
					when_asked_to_build_the__collecting_for__list,
					should_return__jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_tax_records_for_2_Jurisdictions_and_the_first_returned_by_the_repository_has_SubjurisdictionsArePlaintiffs_and_the_second_has_SubjurisdictionsArePlaintiffs_false_and_the_second_is_associated_with_the_Party_being_passed__should_return_the_name_for_Jurisdiction_associated_with_the_Party_passed()
			{
				var @case = new Case
					            {
						            SuitType = SuitType.Suit
					            };

				var wacoTract = new Tract
					                {
						                Case = @case
					                };
				@case.Tracts.Add(wacoTract);

				var wacoPropertyAccount = new TractPropertyAccount
					                          {
						                          Tract = wacoTract
					                          };
				wacoTract.TractPropertyAccounts.Add(wacoPropertyAccount);

				var wacoJurisdiction = new Jurisdiction
					                       {
						                       SubjurisdictionsArePlaintiffs = true
					                       };
				var wacoSubjurisdiction = new Subjurisdiction
					                          {
						                          Jurisdiction = wacoJurisdiction
					                          };
				wacoJurisdiction.Subjurisdictions.Add(wacoSubjurisdiction);

				var wacoTaxRecord = new TractTaxRecord
					                    {
						                    Subjurisdiction = wacoSubjurisdiction,
						                    TractPropertyAccount = wacoPropertyAccount
					                    };
				wacoPropertyAccount.TractTaxRecords.Add(wacoTaxRecord);
				var wacoParty = new Party
					                {
						                PartyType = SuitCaseEntityType.Plaintiff,
						                Case = @case,
						                ClientSubjurisdiction = wacoSubjurisdiction
					                };
				@case.Parties.Add(wacoParty);

				var bosqueJurisdiction = new Jurisdiction
					                         {
						                         SubjurisdictionsArePlaintiffs = false,
						                         PlaintiffLongName = "The County of Bosque, Texas"
					                         };
				var bosqueSubjurisdiction = new Subjurisdiction
					                            {
						                            Jurisdiction = bosqueJurisdiction,
						                            SuitName = "The City of Clifton, Texas",
						                            SelfCollect = false
					                            };
				bosqueJurisdiction.Subjurisdictions.Add(bosqueSubjurisdiction);
				var bosqueParty = new Party
					                  {
						                  ClientSubjurisdiction = bosqueSubjurisdiction,
						                  PartyType = SuitCaseEntityType.Plaintiff,
						                  Case = @case,
						                  ClientType = ClientType.MvbaClient,
						                  Name = "The County of Bosque, Texas"
					                  };
				@case.Parties.Add(bosqueParty);

				var bosqueTract = new Tract();
				@case.Tracts.Add(bosqueTract);
				var bosquePropertyAccount = new TractPropertyAccount
					                            {
						                            Tract = bosqueTract
					                            };
				bosqueTract.TractPropertyAccounts.Add(bosquePropertyAccount);
				var bosqueTaxRecord = new TractTaxRecord
					                      {
						                      TractPropertyAccount = bosquePropertyAccount,
						                      Subjurisdiction = bosqueSubjurisdiction
					                      };
				bosquePropertyAccount.TractTaxRecords.Add(bosqueTaxRecord);

				Repository.Save(wacoJurisdiction);
				Repository.Save(bosqueJurisdiction);
				Repository.Save(wacoTaxRecord);
				Repository.Save(bosqueTaxRecord);

				var result = _collectingForListBuilder.BuildFor(bosqueParty);
				result.Name.ShouldBeEqualTo("The County of Bosque, Texas");
				result.Subjurisdictions.Count.ShouldBeEqualTo(1);
				result.Subjurisdictions.First().Name.ShouldBeEqualTo(bosqueSubjurisdiction.SuitName);
			}

			protected override void Before_Each_Test()
			{
				var mocker = new RhinoAutoMocker<BuildCollectingForList>();
				_collectingForListBuilder = mocker.ClassUnderTest;
				_result = null;
				_jurisdictionPlaintiffLongName = "Henderson 1";
				var @case = new Case();
				Repository.Save(@case);
				_plaintiff = new Party
					             {
						             Name = _jurisdictionPlaintiffLongName,
						             Case = @case,
						             PartyType = SuitCaseEntityType.Plaintiff,
						             ClientType = ClientType.MvbaClient
					             };
				Repository.Save(_plaintiff);

				_intervenor = new Party
					              {
						              Name = "Non-Mvba Client City",
						              ClientType = ClientType.NonMvbaClient,
						              PartyType = SuitCaseEntityType.Intervenor,
						              Case = @case
					              };
				Repository.Save(_intervenor);

				_county = new County
					          {
						          Name = "Williamson"
					          };
				Repository.Save(_county);

				_jurisdiction = new Jurisdiction
					                {
						                PlaintiffLongName = _jurisdictionPlaintiffLongName,
						                SubjurisdictionsArePlaintiffs = false,
						                County = _county
					                };
				Repository.Save(_jurisdiction);

				_subjurisdictions.Clear();
				_collectingForListBuilder = IoCUtility.GetInstance<BuildCollectingForList>();
			}

			private Subjurisdiction CurrentSubjurisdiction => _subjurisdictions.Last();

			public void and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = "District " + (1 + _subjurisdictions.Count);
			}

			public void and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = _jurisdiction.PlaintiffLongName;
			}

			private void should_return__County_of_Henderson_self_collecting_and_Athens_Independent_School_District()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				var subjurisdiction3SuitName = orderedSubjurisdictions.Skip(2).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeTrue();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
				orderedReturnSubjurisdictions.Skip(2).First().IsSelfCollecting.ShouldBeTrue();
				orderedReturnSubjurisdictions.Skip(2).First().Name.ShouldBeEqualTo(subjurisdiction3SuitName);
			}

			private void should_return__intervenor_name()
			{
				_result.Name.ShouldBeEqualTo(_intervenor.Name);
			}

			private void should_return__jurisdiction_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
			}

			private void should_return__jurisdiction_suit_name_and_2_subjurisdiction_with__DisplayOrder__1_2()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.First().DisplayOrderNumber.ShouldBeEqualTo(1);
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().DisplayOrderNumber.ShouldBeEqualTo(2);
			}

			private void should_return__jurisdiction_suit_name_and_2_subjurisdictions_neither_is_self_collecting()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_and_3_subjurisdiction_with_2nd_is_self_collecting()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				var subjurisdiction3SuitName = orderedSubjurisdictions.Skip(2).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
				orderedReturnSubjurisdictions.Skip(2).First().IsSelfCollecting.ShouldBeTrue();
				orderedReturnSubjurisdictions.Skip(2).First().Name.ShouldBeEqualTo(subjurisdiction3SuitName);
			}

			private void should_return__jurisdiction_suit_name_and_for_other()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeTrue();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
				orderedReturnSubjurisdictions.Skip(1).First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.Skip(1).First().Name.ShouldBeEqualTo(subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_and_subjurisdiction_which_is_not_self_collecting()
			{
				var orderedReturnSubjurisdictions = _result.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber);
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
				orderedReturnSubjurisdictions.First().IsSelfCollecting.ShouldBeFalse();
				orderedReturnSubjurisdictions.First().Name.ShouldBeEqualTo(subjurisdiction1SuitName);
			}

			private void should_return__subjurisdiction_suit_name()
			{
				_result.Name.ShouldBeEqualTo(CurrentSubjurisdiction.SuitName);
				_result.Subjurisdictions.Count.ShouldBeEqualTo(0);
			}

			private void that_has_SuitName__Athens_Independent_School_District()
			{
				_subjurisdictions.Last().SuitName = "Athens Independent School District";
			}

			private void that_has_SuitName__County_of_Henderson()
			{
				_subjurisdictions.Last().SuitName = "County of Henderson";
			}

			private void that_has_SuitName__County_of_Henderson_Texas()
			{
				_subjurisdictions.Last().SuitName = "County of Henderson, Texas";
			}

			private void that_has_sequence_1()
			{
				_subjurisdictions.Last().DisplayOrderNumber = 1;
			}

			private void that_has_sequence_2()
			{
				_subjurisdictions.Last().DisplayOrderNumber = 2;
			}

			private void that_has_sequence_3()
			{
				_subjurisdictions.Last().DisplayOrderNumber = 3;
			}

			public void that_is_not_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = false;
			}

			public void that_is_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = true;
			}

			private void when_asked_to_build_the__collecting_for__list()
			{
				_result = _collectingForListBuilder.BuildFor(_plaintiff);
			}

			private void when_asked_to_build_the__collecting_for__list_with_intervenor()
			{
				_result = _collectingForListBuilder.BuildFor(_intervenor);
			}

			private void with_Jurisdiction_LongPlaintiffName__County_of_Henderson()
			{
				_jurisdictionPlaintiffLongName = "County of Henderson";
				_jurisdiction.PlaintiffLongName = _jurisdictionPlaintiffLongName;
			}

			private void with_Party_name_matching_the_Jurisdiction_LongPlaintiffName()
			{
				_plaintiff.Name = _jurisdictionPlaintiffLongName;
			}

			private void with__subjurisdictions_are_plaintiffs__set_to_true()
			{
				_jurisdiction.SubjurisdictionsArePlaintiffs = true;
			}

			private void with_a_Plaintiff_that_has_no_Tracts()
			{
				with_a_Subjurisdiction();
				_plaintiff.Case.Tracts.Clear();
			}

			private void with_a_Subjurisdiction()
			{
				var subjurisdiction = NewTestObject.Subjurisdiction();
				subjurisdiction.Jurisdiction = _jurisdiction;
				Repository.Save(subjurisdiction);

				var tractTaxRecord = NewTestObject.TractTaxRecord(
					x => x.Subjurisdiction = subjurisdiction
					);
				var tractPropertyAccount = NewTestObject.TractPropertyAccount(
					x => x.TractTaxRecords.Add(tractTaxRecord)
					);
				var tract = NewTestObject.Tract(
					x => x.TractPropertyAccounts.Add(tractPropertyAccount)
					);
				var countBefore = _plaintiff.Case.Tracts.Count;
				_plaintiff.Case.Tracts.Add(tract);
				_plaintiff.Case.Tracts.Count.ShouldBeEqualTo(1 + countBefore);

				Repository.Save(tract);
				Repository.Save(tractPropertyAccount);
				Repository.Save(tractTaxRecord);

				_subjurisdictions.Add(subjurisdiction);
			}
		}
	}
}