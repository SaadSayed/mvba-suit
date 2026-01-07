using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class CollectingForDescriptionBuilderTests
	{
		[TestFixture]
		public class When_asked_if_IsMatch : IntegrationTestBase
		{
			private GetCollectingForDescriptionIsMatch _builder;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_builder = IoCUtility.GetInstance<GetCollectingForDescriptionIsMatch>();
			}

			[Test][Retry(2)]
			public void Given_the_tax_record_subjurisdiction_is_not_a_client__should_return_false()
			{
				var taxRecord = new TractTaxRecord
				{
					Subjurisdiction = new Subjurisdiction
					{
						IsClient = false
					}
				};
				var party = new Party();
				var result = _builder.IsMatch(party, taxRecord);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_tax_record_subjurisdiction_is_not_self_collecting_and_the_party_subjurisdiction_is_not_null_and_the_tax_record_and_party_subjurisdictions_have_the_same_Suit_Name__should_return_true()
			{
				var taxRecord = new TractTaxRecord
				{
					Subjurisdiction = new Subjurisdiction
					{
						IsClient = true,
						SubjurisdictionCode = "ABC",
						SelfCollect = false,
						SuitName = "Bob"
					}
				};
				var party = new Party
				{
					ClientSubjurisdiction = new Subjurisdiction
					{
						SubjurisdictionCode = "DEF",
						SuitName = "Bob"
					}
				};
				var result = _builder.IsMatch(party, taxRecord);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_tax_record_subjurisdiction_is_self_collecting__should_return_false_if_the_tax_record_subjurisdiction_is_not_the_Party_subjurisdiction()
			{
				var taxRecord = new TractTaxRecord
				{
					Subjurisdiction = new Subjurisdiction
					{
						IsClient = true,
						SubjurisdictionCode = "ABC",
						SelfCollect = true
					}
				};
				var party = new Party
				{
					ClientSubjurisdiction = new Subjurisdiction
					{
						SubjurisdictionCode = "DEF"
					}
				};
				var result = _builder.IsMatch(party, taxRecord);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_tax_record_subjurisdiction_is_self_collecting__should_return_true_if_the_tax_record_subjurisdiction_is_the_Party_subjurisdiction()
			{
				var subjurisdiction = new Subjurisdiction
				{
					IsClient = true,
					SubjurisdictionCode = "ABC",
					SelfCollect = true
				};
				var taxRecord = new TractTaxRecord
				{
					Subjurisdiction = subjurisdiction
				};
				var party = new Party
				{
					ClientSubjurisdiction = subjurisdiction
				};
				var result = _builder.IsMatch(party, taxRecord);
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_build_the__collecting_for__description_for_documents : IntegrationTestBase
		{
			private readonly List<Subjurisdiction> _subjurisdictions = new List<Subjurisdiction>();
			private BuildCollectingForDescriptionForDocument _collectingForDescriptionBuilder;
			private County _county;
			private Jurisdiction _jurisdiction;
			private string _jurisdictionPlaintiffLongName;
			private Party _plaintiff;
			private string _result;

			protected override void Before_Each_Test()
			{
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
				_collectingForDescriptionBuilder = IoCUtility.GetInstance<BuildCollectingForDescriptionForDocument>();
			}

			private Subjurisdiction CurrentSubjurisdiction => _subjurisdictions.Last();

			private void and_a_client_intervenor_for_that_subjurisdiction_exists()
			{
				var party = new Party
				{
					Name = CurrentSubjurisdiction.SuitName,
					PartyType = SuitCaseEntityType.Intervenor,
					ClientType = ClientType.MvbaClient,
					ClientSubjurisdiction = CurrentSubjurisdiction
				};
				_plaintiff.Case.Parties.Add(party);
			}

			private void and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = "District " + (1 + _subjurisdictions.Count);
			}

			private void and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = _jurisdiction.PlaintiffLongName;
			}

			private void should_return__County_of_Henderson_collecting_for_itself_and_for_Athens_Independent_School_District()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.Where(x => !x.SelfCollect).OrderBy(x => x.DisplayOrderNumber);
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				_result.ShouldBeEqualTo(jurisdictionSuitName + ", collecting property taxes for itself and for " + subjurisdiction1SuitName);
			}

			private void should_return__jurisdiction_suit_name()
			{
				_result.ShouldBeEqualTo(_jurisdiction.PlaintiffLongName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_itself_and_for_other()
			{
				_result.ShouldBeEqualTo(_jurisdiction.PlaintiffLongName + ", collecting property taxes for itself and for " + _subjurisdictions.Last().SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_2_suit_name_and_subjurisdiction_3_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.Where(x => !x.SelfCollect).OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.ShouldBeEqualTo(jurisdictionSuitName + ", collecting property taxes for itself and for " + subjurisdiction1SuitName + " and " + subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_3_suit_name_and_subjurisdiction_1_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.Where(x => !x.SelfCollect).OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.ShouldBeEqualTo(jurisdictionSuitName + ", collecting property taxes for itself and for " + subjurisdiction2SuitName + " and " + subjurisdiction1SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_1_suit_name_and_subjurisdiction_2_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.ShouldBeEqualTo(jurisdictionSuitName + ", collecting property taxes for " + subjurisdiction1SuitName + " and " + subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_2_suit_name_and_subjurisdiction_1_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.ShouldBeEqualTo(jurisdictionSuitName + ", collecting property taxes for " + subjurisdiction2SuitName + " and " + subjurisdiction1SuitName);
			}

			private void should_return__subjurisdiction_suit_name()
			{
				_result.ShouldBeEqualTo(CurrentSubjurisdiction.SuitName);
			}

			private void should_return_the_plaintiff_name()
			{
				_result.ShouldBeEqualTo(_plaintiff.Name);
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

			private void that_is_not_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = false;
			}

			private void that_is_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = true;
			}

			private void when_asked_to_build_the__collecting_for__description()
			{
				_result = _collectingForDescriptionBuilder.BuildForDocument(_plaintiff);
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

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and__subjurisdictions_are_plaintiffs__is_true_and_its_suit_name_is_different_from_the_party_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with__subjurisdictions_are_plaintiffs__set_to_true,
					when_asked_to_build_the__collecting_for__description,
					should_return__subjurisdiction_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_not_self_collecting_and_a_client_intervenor_for_that_subjurisdiction_exists()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					and_a_client_intervenor_for_that_subjurisdiction_exists,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_not_self_collecting_and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_self_collecting()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_that_are_not_self_collecting_and_their_suit_name_is_different_from_the_jurisdiction_suit_name_with_processing_sequences_1_and_2()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					that_has_sequence_1,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					that_has_sequence_2,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_1_suit_name_and_subjurisdiction_2_suit_name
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_2_suit_name_and_subjurisdiction_1_suit_name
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_itself_and_for_other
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_3_suit_name_and_subjurisdiction_1_suit_name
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
					that_has_SuitName__County_of_Henderson_Texas,
					when_asked_to_build_the__collecting_for__description,
					should_return__County_of_Henderson_collecting_for_itself_and_for_Athens_Independent_School_District
				);
			}

			[Test][Retry(2)]
			public void Given_3_Subjurisdictions_where_the_first_is_self_collecting_and_the_second_and_third_are_not_self_collecting_and_their_suit_name_is_different_from_the_jurisdiction_suit_name_with_processing_sequences_1_2_3()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					that_has_sequence_1,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					that_has_sequence_2,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_3,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_2_suit_name_and_subjurisdiction_3_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_a_Plaintiff_that_has_no_Tracts()
			{
				Test.Verify(
					with_a_Plaintiff_that_has_no_Tracts,
					when_asked_to_build_the__collecting_for__description,
					should_return_the_plaintiff_name
				);
			}
		}

		[TestFixture]
		public class When_asked_to_build_the__collecting_for__list_for_web : IntegrationTestBase
		{
			private readonly List<Subjurisdiction> _subjurisdictions = new List<Subjurisdiction>();
			private BuildCollectingForDescriptionForWeb _collectingForDescriptionBuilder;
			private County _county;
			private Jurisdiction _jurisdiction;
			private string _jurisdictionPlaintiffLongName;
			private Party _plaintiff;
			private CollectingForModel _result;

			protected override void Before_Each_Test()
			{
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
				_collectingForDescriptionBuilder = IoCUtility.GetInstance<BuildCollectingForDescriptionForWeb>();
			}

			private Subjurisdiction CurrentSubjurisdiction => _subjurisdictions.Last();

			private void and_its_suit_name_is_different_from_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = "District " + (1 + _subjurisdictions.Count);
			}

			private void and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				CurrentSubjurisdiction.SuitName = _jurisdiction.PlaintiffLongName;
			}

			private void should_return__County_of_Henderson_collecting_for_itself_and_for_Athens_Independent_School_District()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.Where(x => !x.SelfCollect).OrderBy(x => x.DisplayOrderNumber);
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				_result.CollectingFor.ShouldBeEqualTo(jurisdictionSuitName + System.Environment.NewLine + "\t" + subjurisdiction1SuitName);
			}

			private void should_return__jurisdiction_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				_result.Name.ShouldBeEqualTo(jurisdictionSuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_itself_and_for_other()
			{
				_result.CollectingFor.ShouldBeEqualTo(_jurisdiction.PlaintiffLongName + System.Environment.NewLine + "\t" + _subjurisdictions.Last().SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_2_suit_name_and_subjurisdiction_3_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.Where(x => !x.SelfCollect).OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.CollectingFor.ShouldBeEqualTo(jurisdictionSuitName + System.Environment.NewLine + "\t" + subjurisdiction1SuitName + System.Environment.NewLine + "\t" + subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_3_suit_name_and_subjurisdiction_1_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.Where(x => !x.SelfCollect).OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.CollectingFor.ShouldBeEqualTo(jurisdictionSuitName + System.Environment.NewLine + "\t" + subjurisdiction1SuitName + System.Environment.NewLine + "\t" + subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_1_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var subjurisdictionSuitName = _subjurisdictions.First().SuitName;
				_result.CollectingFor.ShouldBeEqualTo(jurisdictionSuitName + System.Environment.NewLine + "\t" + subjurisdictionSuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_1_suit_name_and_subjurisdiction_2_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.CollectingFor.ShouldBeEqualTo(jurisdictionSuitName + System.Environment.NewLine + "\t" + subjurisdiction1SuitName + System.Environment.NewLine + "\t" + subjurisdiction2SuitName);
			}

			private void should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_2_suit_name_and_subjurisdiction_1_suit_name()
			{
				var jurisdictionSuitName = _jurisdiction.PlaintiffLongName;
				var orderedSubjurisdictions = _subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ToList();
				var subjurisdiction1SuitName = orderedSubjurisdictions.First().SuitName;
				var subjurisdiction2SuitName = orderedSubjurisdictions.Skip(1).First().SuitName;
				_result.CollectingFor.ShouldBeEqualTo(jurisdictionSuitName + System.Environment.NewLine + "\t" + subjurisdiction1SuitName + System.Environment.NewLine + "\t" + subjurisdiction2SuitName);
			}

			private void should_return__subjurisdiction_suit_name()
			{
				_result.CollectingFor.ShouldBeEqualTo(CurrentSubjurisdiction.SuitName);
			}

			private void should_return_the_plaintiff_name()
			{
				_result.CollectingFor.ShouldBeEqualTo(_plaintiff.Name);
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

			private void that_is_not_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = false;
			}

			private void that_is_self_collecting()
			{
				CurrentSubjurisdiction.SelfCollect = true;
			}

			private void when_asked_to_build_the__collecting_for__description()
			{
				_result = _collectingForDescriptionBuilder.BuildForWeb(_plaintiff);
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

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and__subjurisdictions_are_plaintiffs__is_true_and_its_suit_name_is_different_from_the_party_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with__subjurisdictions_are_plaintiffs__set_to_true,
					when_asked_to_build_the__collecting_for__description,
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_1_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_not_self_collecting_and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					and_its_suit_name_is_the_same_as_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_1_Subjurisdiction_and_it_is_self_collecting()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_2_Subjurisdictions_that_are_not_self_collecting_and_their_suit_name_is_different_from_the_jurisdiction_suit_name_with_processing_sequences_1_and_2()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					that_has_sequence_1,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					that_has_sequence_2,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_1_suit_name_and_subjurisdiction_2_suit_name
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_subjurisdiction_2_suit_name_and_subjurisdiction_1_suit_name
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_itself_and_for_other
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name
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
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_3_suit_name_and_subjurisdiction_1_suit_name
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
					that_has_SuitName__County_of_Henderson_Texas,
					when_asked_to_build_the__collecting_for__description,
					should_return__County_of_Henderson_collecting_for_itself_and_for_Athens_Independent_School_District
				);
			}

			[Test][Retry(2)]
			public void Given_3_Subjurisdictions_where_the_first_is_self_collecting_and_the_second_and_third_are_not_self_collecting_and_their_suit_name_is_different_from_the_jurisdiction_suit_name_with_processing_sequences_1_2_3()
			{
				Test.Verify(
					with_a_Subjurisdiction,
					that_is_self_collecting,
					that_has_sequence_1,
					with_a_Subjurisdiction,
					that_is_not_self_collecting,
					that_has_sequence_2,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					with_a_Subjurisdiction,
					that_has_sequence_3,
					that_is_not_self_collecting,
					and_its_suit_name_is_different_from_the_jurisdiction_suit_name,
					when_asked_to_build_the__collecting_for__description,
					should_return__jurisdiction_suit_name_collecting_for_itself_and_for_subjurisdiction_2_suit_name_and_subjurisdiction_3_suit_name
				);
			}

			[Test][Retry(2)]
			public void Given_a_Plaintiff_that_has_no_Tracts()
			{
				Test.Verify(
					with_a_Plaintiff_that_has_no_Tracts,
					when_asked_to_build_the__collecting_for__description,
					should_return_the_plaintiff_name
				);
			}
		}
	}
}