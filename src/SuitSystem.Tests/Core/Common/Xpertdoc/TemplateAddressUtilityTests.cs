using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Tests.Core.Common.Xpertdoc
{
	[UsedImplicitly]
	public class TemplateAddressUtilityTests
	{
		[TestFixture]
		public class When_asked_to_convert_ContactDetails_ToInlineAddress
		{
			private string _careOf;
			private string _city;
			private string _county;
			private string _expected;
			private string _faxNumber;
			private string _phoneNumber;
			private string _result;
			private string _separator;
			private ContactDetailsState _state;
			private string _street;
			private string _zipCode;
			private string _zipPlus;
			private string _countryName;
			private bool _isForeign;

			[SetUp]
			public void SetUp()
			{
				_result = null;
				_careOf = null;
				_street = null;
				_city = null;
				_countryName = null;
				_isForeign = false;
				_county = null;
				_state = null;
				_zipCode = null;
				_zipPlus = null;
				_phoneNumber = null;
				_faxNumber = null;
			}

			[Test][Retry(2)]
			public void Given_all_non_empty_values_and_non_US_and_comma_separator()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Texas 78665", "Canada", "512 555 1212", "Fax: 512 555 9991" }.Join(", ");
				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_us_country,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_comma_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_state_and_non_US_and_comma_separator()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock 78665", "Canada", "512 555 1212", "Fax: 512 555 9991" }.Join(", ");
				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_empty_state,
					with_non_us_country,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_comma_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			private void with_non_us_country()
			{
				_countryName = "Canada";
				_isForeign = true;
			}

			[Test][Retry(2)]
			public void Given_all_non_empty_values_and_US_and_comma_separator()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(", ");
				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_comma_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_all_non_empty_values_and_newline_separator()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);
				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_careOf()
			{
				_expected = new[] { "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);
				Test.Verify(
					with_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_careOf_street_and_city()
			{
				_expected = new[] { "Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_empty_care_of,
					with_empty_street,
					with_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_city()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_county()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_fax_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_phone_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_state()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_street()
			{
				_expected = new[] { "Bob Jones", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_zipCode()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_zipPlus()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_careOf()
			{
				_expected = new[] { "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_null_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_city()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_null_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_county()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_null_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_fax_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_null_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_phone_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_null_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_state()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_null_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_street()
			{
				_expected = new[] { "Bob Jones", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_null_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_zipCode()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_null_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_zipPlus()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_null_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_state_Louisiana()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson Parish, Louisiana 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_state_Louisiana,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_country_Mexico()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "78665 Round Rock, Louisiana", "Mexico", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_state_Louisiana,
					with_non_empty_zipCode,
					with_empty_zipPlus,
					with_country_Mexico,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					with_newline_separator,
					when_asked_to_convert_ToInlineAddress,
					should_produce_the_expected_result
				);
			}

			private void should_produce_the_expected_result()
			{
				_result.ShouldBeEqualTo(_expected);
			}
			
			private void with_country_Mexico()
			{
				_countryName = "Mexico";
				_isForeign = true;
			}

			private void when_asked_to_convert_ToInlineAddress()
			{
				_result = TemplateAddressUtility.ToInlineAddress(
					_careOf,
					_street,
					_city,
					_state,
					_countryName,
					_isForeign,
					_county,
					_zipCode,
					_zipPlus,
					_phoneNumber,
					_faxNumber,
					_separator);
			}

			private void with_comma_separator()
			{
				_separator = ", ";
			}

			private void with_empty_care_of()
			{
				_careOf = "";
			}

			private void with_empty_city()
			{
				_city = "";
			}

			private void with_empty_county()
			{
				_county = "";
			}

			private void with_empty_fax_number()
			{
				_faxNumber = "";
			}

			private void with_empty_phone_number()
			{
				_phoneNumber = "";
			}

			private void with_empty_state()
			{
				_state = new ContactDetailsState();
			}

			private void with_empty_street()
			{
				_street = "";
			}

			private void with_empty_zipCode()
			{
				_zipCode = "";
			}

			private void with_empty_zipPlus()
			{
				_zipPlus = "";
			}

			private void with_newline_separator()
			{
				_separator = System.Environment.NewLine;
			}

			private void with_non_empty_care_of()
			{
				_careOf = "Bob Jones";
			}

			private void with_non_empty_city()
			{
				_city = "Round Rock";
			}

			private void with_non_empty_county()
			{
				_county = "Williamson";
			}

			private void with_non_empty_fax_number()
			{
				_faxNumber = "512 555 9991";
			}

			private void with_non_empty_phone_number()
			{
				_phoneNumber = "512 555 1212";
			}

			private void with_non_empty_state()
			{
				_state = new ContactDetailsState
				         {
					         Name = "Texas",
					         StateCode = "TX"
				         };
			}

			private void with_non_empty_street()
			{
				_street = "700 Jeffrey Way";
			}

			private void with_non_empty_zipCode()
			{
				_zipCode = "78665";
			}

			private void with_non_empty_zipPlus()
			{
				_zipPlus = "1234";
			}

			private void with_null_care_of()
			{
				_careOf = null;
			}

			private void with_null_city()
			{
				_city = null;
			}

			private void with_null_county()
			{
				_county = null;
			}

			private void with_null_fax_number()
			{
				_faxNumber = null;
			}

			private void with_null_phone_number()
			{
				_phoneNumber = null;
			}

			private void with_null_state()
			{
				_state = null;
			}

			private void with_null_street()
			{
				_street = null;
			}

			private void with_null_zipCode()
			{
				_zipCode = null;
			}

			private void with_null_zipPlus()
			{
				_zipPlus = null;
			}

			private void with_state_Louisiana()
			{
				_state = new ContactDetailsState
				         {
					         Name = "Louisiana"
				         };
			}
		}

		[TestFixture]
		public class When_asked_to_convert_ContactDetails_ToLetterAddress
		{
			private string _careOf;
			private string _city;
			private string _county;
			private string _expected;
			private string _faxNumber;
			private string _phoneNumber;
			private string _result;
			private ContactDetailsState _state;
			private string _street;
			private string _zipCode;
			private string _zipPlus;
			private string _countryName;
			private bool _isForeign;

			[SetUp]
			public void SetUp()
			{
				_result = null;
				_careOf = null;
				_street = null;
				_city = null;
				_countryName = null;
				_isForeign = false;
				_county = null;
				_state = null;
				_zipCode = null;
				_zipPlus = null;
				_phoneNumber = null;
				_faxNumber = null;
			}

			[Test][Retry(2)]
			public void Given_empty_careOf()
			{
				_expected = new[] { "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);
				Test.Verify(
					with_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_non_empty_state_and_non_US()
			{
				_expected = new[] { "700 Jeffrey Way", "Round Rock, Texas 78665", "Canada", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);
				Test.Verify(
					with_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_US_country,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_state_and_non_US()
			{
				_expected = new[] { "700 Jeffrey Way", "Round Rock 78665", "Canada", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);
				Test.Verify(
					with_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_empty_state,
					with_non_US_country,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			private void with_non_US_country()
			{
				_countryName = "Canada";
				_isForeign = true;
			}

			[Test][Retry(2)]
			public void Given_empty_careOf_street_and_city()
			{
				_expected = new[] { "Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_empty_care_of,
					with_empty_street,
					with_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_city()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_county()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_fax_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_phone_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_state()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_street()
			{
				_expected = new[] { "Bob Jones", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_zipCode()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_empty_zipPlus()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_careOf()
			{
				_expected = new[] { "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_null_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_city()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_null_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_county()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_null_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_fax_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_null_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_phone_number()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665-1234", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_null_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_state()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_null_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_street()
			{
				_expected = new[] { "Bob Jones", "Round Rock, Williamson County, Texas 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_null_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_zipCode()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_null_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_null_zipPlus()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson County, Texas 78665", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_non_empty_state,
					with_non_empty_zipCode,
					with_null_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_state_Louisiana()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "Round Rock, Williamson Parish, Louisiana 78665-1234", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_state_Louisiana,
					with_non_empty_zipCode,
					with_non_empty_zipPlus,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			[Test][Retry(2)]
			public void Given_country_Mexico()
			{
				_expected = new[] { "Bob Jones", "700 Jeffrey Way", "78665 Round Rock, Louisiana", "Mexico", "512 555 1212", "Fax: 512 555 9991" }.Join(System.Environment.NewLine);

				Test.Verify(
					with_non_empty_care_of,
					with_non_empty_street,
					with_non_empty_city,
					with_non_empty_county,
					with_state_Louisiana,
					with_non_empty_zipCode,
					with_empty_zipPlus,
					with_country_Mexico,
					with_non_empty_phone_number,
					with_non_empty_fax_number,
					when_asked_to_convert_ToLetterAddress,
					should_produce_the_expected_result
					);
			}

			private void should_produce_the_expected_result()
			{
				_result.ShouldBeEqualTo(_expected);
			}

			private void when_asked_to_convert_ToLetterAddress()
			{
				_result = TemplateAddressUtility.ToLetterAddress(
					_careOf,
					_street,
					_city,
					_state,
					_countryName,
					_isForeign,
					_county,
					_zipCode,
					_zipPlus,
					_phoneNumber,
					_faxNumber);
			}

			private void with_empty_care_of()
			{
				_careOf = "";
			}

			private void with_empty_city()
			{
				_city = "";
			}

			private void with_empty_county()
			{
				_county = "";
			}

			private void with_empty_fax_number()
			{
				_faxNumber = "";
			}

			private void with_empty_phone_number()
			{
				_phoneNumber = "";
			}

			private void with_empty_state()
			{
				_state = new ContactDetailsState();
			}

			private void with_empty_street()
			{
				_street = "";
			}

			private void with_empty_zipCode()
			{
				_zipCode = "";
			}

			private void with_empty_zipPlus()
			{
				_zipPlus = "";
			}

			private void with_non_empty_care_of()
			{
				_careOf = "Bob Jones";
			}

			private void with_non_empty_city()
			{
				_city = "Round Rock";
			}

			private void with_non_empty_county()
			{
				_county = "Williamson";
			}

			private void with_non_empty_fax_number()
			{
				_faxNumber = "512 555 9991";
			}

			private void with_non_empty_phone_number()
			{
				_phoneNumber = "512 555 1212";
			}

			private void with_non_empty_state()
			{
				_state = new ContactDetailsState
				         {
					         Name = "Texas",
					         StateCode = "TX"
				         };
			}

			private void with_non_empty_street()
			{
				_street = "700 Jeffrey Way";
			}

			private void with_non_empty_zipCode()
			{
				_zipCode = "78665";
			}

			private void with_country_Mexico()
			{
				_countryName = "Mexico";
				_isForeign = true;
			}

			private void with_non_empty_zipPlus()
			{
				_zipPlus = "1234";
			}

			private void with_null_care_of()
			{
				_careOf = null;
			}

			private void with_null_city()
			{
				_city = null;
			}

			private void with_null_county()
			{
				_county = null;
			}

			private void with_null_fax_number()
			{
				_faxNumber = null;
			}

			private void with_null_phone_number()
			{
				_phoneNumber = null;
			}

			private void with_null_state()
			{
				_state = null;
			}

			private void with_null_street()
			{
				_street = null;
			}

			private void with_null_zipCode()
			{
				_zipCode = null;
			}

			private void with_null_zipPlus()
			{
				_zipPlus = null;
			}

			private void with_state_Louisiana()
			{
				_state = new ContactDetailsState
				         {
					         Name = "Louisiana"
				         };
			}
		}
	}
}