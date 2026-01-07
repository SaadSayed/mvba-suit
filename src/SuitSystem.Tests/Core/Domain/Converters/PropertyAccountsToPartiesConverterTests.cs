using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.Converters
{
	[UsedImplicitly]
	public class PropertyAccountsToPartiesConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert
		{
			private List<Party> _result;
			private List<TractPropertyAccount> _source;

			[SetUp]
			public void BeforeEachTest()
			{
				_source = new List<TractPropertyAccount>();
			}

			[Test][Retry(2)]
			public void Given_PropertyAccounts_that_have_TaxRecords_for_Subjurisdictions_that_can_be_Plaintiffs()
			{
				Test.Verify(
					with_PropertyAccounts_that_have_TaxRecords,
					with_Subjurisdictions_that_can_be_Plaintiffs,
					with_at_least_one_Jurisdiction_used_on_two_different_Subjurisdictions,
					with_at_least_one_Subjurisdiction_used_on_two_different_tax_records,
					when_convert_is_called,
					should_get_one_party_for_each_unique_Subjurisdiction);
			}

			[Test][Retry(2)]
			public void Given_PropertyAccounts_that_have_TaxRecords_for_Subjurisdictions_that_cannot_be_Plaintiffs()
			{
				Test.Verify(
					with_PropertyAccounts_that_have_TaxRecords,
					with_Subjurisdictions_that_cannot_be_Plaintiffs,
					with_at_least_one_Jurisdiction_used_on_two_different_Subjurisdictions,
					with_at_least_one_Subjurisdiction_used_on_two_different_tax_records,
					when_convert_is_called,
					should_get_one_party_for_each_unique_Jurisdiction);
			}

			private static TractPropertyAccount GetPropertyAccount()
			{
				var tractPropertyAccount = NewTestObject.TractPropertyAccount();
				tractPropertyAccount.TractTaxRecords.Add(NewTestObject.TractTaxRecord());
				tractPropertyAccount.Tract = NewTestObject.Tract();
				return tractPropertyAccount;
			}

			private void SetSubjurisdictionsCanBePlaintiffsFlag(bool value)
			{
				_source
					.SelectMany(x => x.TractTaxRecords)
					.Select(x => x.Subjurisdiction)
					.ForEach(x =>
						{
							x.Jurisdiction = new Jurisdiction
								{
									JurisdictionCode = Guid.NewGuid().ToString(),
									SubjurisdictionsArePlaintiffs = value
								};
						});
			}

			private void should_get_one_party_for_each_unique_Jurisdiction()
			{
				var distinctJurisdictions = _source
					.SelectMany(x => x.TractTaxRecords)
					.Select(x => x.Subjurisdiction)
					.Select(x => x.Jurisdiction.PlaintiffLongName)
					.Distinct();
				_result.Count.ShouldBeEqualTo(distinctJurisdictions.Count());
			}

			private void should_get_one_party_for_each_unique_Subjurisdiction()
			{
				var distinctSubjurisdictions = _source
					.SelectMany(x => x.TractTaxRecords)
					.GroupBy(x => x.Subjurisdiction.Jurisdiction.Id + "|" + x.Subjurisdiction.SuitName)
					.Select(x => x.First())
					.Distinct();
				_result.Count.ShouldBeEqualTo(distinctSubjurisdictions.Count());
			}

			private void when_convert_is_called()
			{
				_result = ConvertToParties.Convert(_source).ToList();
			}

			private void with_PropertyAccounts_that_have_TaxRecords()
			{
				_source.Add(GetPropertyAccount());
				_source.Add(GetPropertyAccount());
				_source.Add(GetPropertyAccount());
			}

			private void with_Subjurisdictions_that_can_be_Plaintiffs()
			{
				SetSubjurisdictionsCanBePlaintiffsFlag(true);
			}

			private void with_Subjurisdictions_that_cannot_be_Plaintiffs()
			{
				SetSubjurisdictionsCanBePlaintiffsFlag(false);
			}

			private void with_at_least_one_Jurisdiction_used_on_two_different_Subjurisdictions()
			{
				var firstPropertyAccount = _source[0];
				var middlePropertyAccount = _source.First(x => x != firstPropertyAccount);
				var lastPropertyAccount = _source.First(x => x != firstPropertyAccount && x != middlePropertyAccount);

				// make sure there is a duplicate subjurisdiction
				var duplicateJurisdiction = firstPropertyAccount.Jurisdiction;
				lastPropertyAccount
					.TractTaxRecords
					.First()
					.Subjurisdiction.Jurisdiction = duplicateJurisdiction;
			}

			private void with_at_least_one_Subjurisdiction_used_on_two_different_tax_records()
			{
				var firstPropertyAccount = _source.First();
				var middlePropertyAccount = _source.First(x => x != firstPropertyAccount);
				var lastPropertyAccount = _source.First(x => x != firstPropertyAccount && x != middlePropertyAccount);

				// make sure there is a duplicate subjurisdiction
				var duplicateSubjurisdiction = firstPropertyAccount
					.TractTaxRecords
					.First()
					.Subjurisdiction;
				lastPropertyAccount
					.TractTaxRecords
					.First()
					.Subjurisdiction = duplicateSubjurisdiction;
			}
		}

		[TestFixture]
		public class When_asked_to_create_a_party
		{
			private int _displayOrderNumber;
			private string _intervenorName;
			private string _plaintiffName;
			private Party _result;
			private Subjurisdiction _subjurisdiction;

			[Test][Retry(2)]
			public void Given_the_intervenor_is_a_client()
			{
				Test.Verify(
					with_an_intervenor_name,
					with__is_client__set_to_true,
					with_display_order_number_3,
					when_asked_to_create_an_intervenor,
					should_set_the_client_type_to_Mvba_client,
					should_set_the_party_type_to_Intervenor,
					should_set_the_party_name_to_the_intervenor_name,
					should_set_the_display_order_number_to_3
					);
			}

			[Test][Retry(2)]
			public void Given_the_intervenor_is_not_a_client()
			{
				Test.Verify(
					with_an_intervenor_name,
					with__is_client__set_to_false,
					with_display_order_number_3,
					when_asked_to_create_an_intervenor,
					should_set_the_party_type_to_Plaintiff,
					should_set_the_party_name_to_the_intervenor_name,
					should_set_the_display_order_number_to_3
					);
			}

			[Test][Retry(2)]
			public void Given_the_plaintiff_is_a_client()
			{
				Test.Verify(
					with_a_plaintiff_name,
					with__is_client__set_to_true,
					with_display_order_number_3,
					when_asked_to_create_a_petition,
					should_set_the_client_type_to_Mvba_client,
					should_set_the_party_type_to_Plaintiff,
					should_set_the_party_name_to_the_plaintiff_name,
					should_set_the_display_order_number_to_3
					);
			}

			[Test][Retry(2)]
			public void Given_the_plaintiff_is_not_a_client()
			{
				Test.Verify(
					with_a_plaintiff_name,
					with__is_client__set_to_false,
					with_display_order_number_3,
					when_asked_to_create_a_petition,
					should_set_the_client_type_to_Mvba_client,
					should_set_the_party_type_to_Intervenor,
					should_set_the_party_name_to_the_plaintiff_name,
					should_set_the_display_order_number_to_3
					);
			}

			private void should_set_the_client_type_to_Mvba_client()
			{
				_result.ClientType.ShouldBeEqualTo(ClientType.MvbaClient);
			}

			private void should_set_the_display_order_number_to_3()
			{
				_result.DisplayOrderNumber.ShouldBeEqualTo(3);
			}

			private void should_set_the_party_name_to_the_intervenor_name()
			{
				_result.Name.ShouldBeEqualTo(_intervenorName);
			}

			private void should_set_the_party_name_to_the_plaintiff_name()
			{
				_result.Name.ShouldBeEqualTo(_plaintiffName);
			}

			private void should_set_the_party_type_to_Intervenor()
			{
				_result.PartyType.ShouldBeEqualTo(SuitCaseEntityType.Intervenor);
			}

			private void should_set_the_party_type_to_Plaintiff()
			{
				_result.PartyType.ShouldBeEqualTo(SuitCaseEntityType.Plaintiff);
			}

			private void when_asked_to_create_a_petition()
			{
				_result = ConvertToParties.CreateParty(_subjurisdiction, _plaintiffName, SuitType.Suit, _displayOrderNumber);
			}

			private void when_asked_to_create_an_intervenor()
			{
				_result = ConvertToParties.CreateParty(_subjurisdiction, _intervenorName, SuitType.Intervention, _displayOrderNumber);
			}

			private void with__is_client__set_to_false()
			{
				_subjurisdiction = new Subjurisdiction
					{
						Id = 1,
						IsClient = false
					};
			}

			private void with__is_client__set_to_true()
			{
				_subjurisdiction = new Subjurisdiction
					{
						Id = 1,
						IsClient = true
					};
			}

			private void with_a_plaintiff_name()
			{
				_plaintiffName = "Bob";
			}

			private void with_an_intervenor_name()
			{
				_intervenorName = "John";
			}

			private void with_display_order_number_3()
			{
				_displayOrderNumber = 3;
			}
		}
	}
}