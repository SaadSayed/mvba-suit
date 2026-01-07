using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class LetterPhoneNumberTypeTests
	{
		[TestFixture]
		public class When_asked_to_get_the_phone_number_if_valid
		{
			[Test][Retry(2)]
			public void Given_Alternate_type_and_Jurisdiction_AlternatePhoneNumber_contains_only_whitespace__Should_return_null()
			{
				var phoneType = LetterPhoneNumberType.Alternate;
				var jurisdiction = new Jurisdiction
				{
					AlternatePhoneNumber = "\r\n\t "
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Alternate_type_and_Jurisdiction_AlternatePhoneNumber_is_empty_Number__Should_return_null()
			{
				var phoneType = LetterPhoneNumberType.Alternate;
				var jurisdiction = new Jurisdiction
				{
					AlternatePhoneNumber = ""
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Alternate_type_and_Jurisdiction_AlternatePhoneNumber_is_null__Should_return_null()
			{
				var phoneType = LetterPhoneNumberType.Alternate;
				var jurisdiction = new Jurisdiction
				{
					AlternatePhoneNumber = null
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Alternate_type_and_Jurisdiction_AlternatePhoneNumber_is_valid__Should_return_the_phone_number()
			{
				var phoneType = LetterPhoneNumberType.Alternate;
				var jurisdiction = new Jurisdiction
				{
					AlternatePhoneNumber = "123-4567"
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeEqualTo(jurisdiction.AlternatePhoneNumber);
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_type_and_Jurisdiction_Phone_has_a_null_Number__Should_return_null()
			{
				var phoneType = LetterPhoneNumberType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					Phone = new Phone
					{
						Number = null
					}
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_type_and_Jurisdiction_Phone_has_a_Number_containing_only_whitespace__Should_return_null()
			{
				var phoneType = LetterPhoneNumberType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					Phone = new Phone
					{
						Number = "\r\n\t "
					}
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_type_and_Jurisdiction_Phone_has_an_empty_Number__Should_return_null()
			{
				var phoneType = LetterPhoneNumberType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					Phone = new Phone
					{
						Number = ""
					}
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_type_and_Jurisdiction_Phone_is_null__Should_return_null()
			{
				var phoneType = LetterPhoneNumberType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					Phone = null
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_type_and_Jurisdiction_Phone_is_valid__Should_return_the_phone_number_as_a_string()
			{
				var phoneType = LetterPhoneNumberType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					Phone = new Phone
					{
						Number = "123-4567"
					}
				};
				var result = phoneType.GetPhoneNumberIfValid(jurisdiction);
				result.ShouldBeEqualTo(jurisdiction.Phone.ToString());
			}
		}
	}
}