using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Web.Tests.Core.Domain.Converters.ConvertToPartiesTests
{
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
			_result = ConvertToPartiesAction.CreateParty(_subjurisdiction, _plaintiffName, SuitType.Suit, _displayOrderNumber);
		}

		private void when_asked_to_create_an_intervenor()
		{
			_result = ConvertToPartiesAction.CreateParty(_subjurisdiction, _intervenorName, SuitType.Intervention, _displayOrderNumber);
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