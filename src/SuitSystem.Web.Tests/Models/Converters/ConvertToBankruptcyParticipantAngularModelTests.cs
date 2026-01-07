using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToBankruptcyParticipantAngularModelTests
	{
		[TestFixture]
		public class When_asked_to_Convert : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_source_has_phone__Should_populate_the_field()
			{
				var converter = IoCUtility.GetInstance<ConvertToBankruptcyParticipantAngularModel>();
				var input = FillMinimalParticipant();
				input.Phone = new Phone{Number = "5125551212"};
				var result = converter.Convert(input);
				result.Phone.Number.ShouldBeEqualTo("5125551212");
			}
			[Test][Retry(2)]
			public void Given_source_has_fax__Should_populate_the_field()
			{
				var converter = IoCUtility.GetInstance<ConvertToBankruptcyParticipantAngularModel>();
				var input = FillMinimalParticipant();
				input.Fax = new Phone{Number = "3733318372"};
				var result = converter.Convert(input);
				result.Fax.Number.ShouldBeEqualTo("3733318372");
			}
			[Test][Retry(2)]
			public void Given_source_has_both_phone_and_fax__Should_populate_both()
			{
				var converter = IoCUtility.GetInstance<ConvertToBankruptcyParticipantAngularModel>();
				var input = FillMinimalParticipant();
				input.Phone = new Phone{Number = "5125551212"};
				input.Fax = new Phone { Number = "3733318372" };
				var result = converter.Convert(input);
				result.Phone.Number.ShouldBeEqualTo("5125551212");
				result.Fax.Number.ShouldBeEqualTo("3733318372");
			}

			private static Participant FillMinimalParticipant()
			{
				var participant = new Participant
				{
					BankruptcyCase = new BankruptcyCase()
				};
				return participant;
			}
		}
	}
}