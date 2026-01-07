using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.Model.Extensions
{
	[UsedImplicitly]
	public class ContactDetailsExtensionsTests
	{
		[TestFixture]
		public class When_asked_to_convert_ContactDetails_to_Letter_Address
		{
			private ContactDetails _contactDetails;
			private string _expectedAddress;

			[SetUp]
			public void SetUp()
			{
				_contactDetails = new ContactDetails
				                  {
					                  Street = "700 Jeffrey Way, Suite 100",
					                  City = "Round Rock",
					                  State = new ContactDetailsState
					                          {
						                          StateCode = "TX",
						                          Name = "Texas"
					                          },
					                  ZipCode = "78665",
					                  ZipPlus = "1234"
				                  };
			}

			[Test][Retry(2)]
			public void Given_all_address_fields_are_populated__Should_display_the_contact_details_in_the_default_format()
			{
				_expectedAddress = $"700 Jeffrey Way, Suite 100{System.Environment.NewLine}Round Rock, Texas 78665-1234";
				_contactDetails.ToLetterAddress().ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_non_null_county__Should_include_county()
			{
				_contactDetails.County = "Williamson";
				_expectedAddress = $"700 Jeffrey Way, Suite 100{System.Environment.NewLine}Round Rock, Williamson County, Texas 78665-1234";
				_contactDetails.ToLetterAddress().ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_null_ZipPlus__Should_not_include_zipplus()
			{
				_contactDetails.ZipPlus = null;
				_expectedAddress = $"700 Jeffrey Way, Suite 100{System.Environment.NewLine}Round Rock, Texas 78665";
				_contactDetails.ToLetterAddress().ShouldBeEqualTo(_expectedAddress);
			}
		}

		[TestFixture]
		public class When_asked_to_format_ContactDetails_with_a_specific_separator
		{
			private ContactDetails _contactDetails;
			private string _expectedAddress;

			[SetUp]
			public void SetUp()
			{
				_contactDetails = new ContactDetails
				                  {
					                  Street = "700 Jeffrey Way, Suite 100",
					                  City = "Round Rock",
					                  State = new ContactDetailsState
					                          {
						                          StateCode = "TX",
						                          Name = "Texas"
					                          },
					                  ZipCode = "78665",
					                  ZipPlus = "1234"
				                  };
			}

			[Test][Retry(2)]
			public void Given_all_address_fields_are_populated__Should_display_the_contact_details_separated_by_the_delimiter()
			{
				_expectedAddress = "700 Jeffrey Way, Suite 100, Round Rock, Texas 78665-1234";
				_contactDetails.FormatUsingSeparator(", ").ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_county_name_and_comma_delimiter__Should_include_county()
			{
				_contactDetails.County = "Williamson";
				_expectedAddress = "700 Jeffrey Way, Suite 100, Round Rock, Williamson County, Texas 78665-1234";
				_contactDetails.FormatUsingSeparator(", ").ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_county_name_and_newline_delimiter__Should_include_county()
			{
				_contactDetails.County = "Williamson";
				_expectedAddress = $"700 Jeffrey Way, Suite 100{System.Environment.NewLine}Round Rock, Williamson County, Texas 78665-1234";
				_contactDetails.FormatUsingSeparator(System.Environment.NewLine).ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_county_name_and_state_Louisiana__Should_say_Parish_instead_of_County()
			{
				_contactDetails.State = new ContactDetailsState
				                        {
					                        Name = "Louisiana"
				                        };
				_contactDetails.County = "Williamson";
				_expectedAddress = "700 Jeffrey Way, Suite 100, Round Rock, Williamson Parish, Louisiana 78665-1234";
				_contactDetails.FormatUsingSeparator(", ").ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_non_empty_Fax_number__Should_include_fax_number()
			{
				_contactDetails.PhoneNumber = "(512) 323-1234";
				_contactDetails.FaxNumber = "(512) 423-1234";

				_expectedAddress =
					"700 Jeffrey Way, Suite 100, Round Rock, Texas 78665-1234, (512) 323-1234, Fax: (512) 423-1234";

				_contactDetails.FormatUsingSeparator(", ").ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_non_empty_Phone_number__Should_include_telephone_number()
			{
				_contactDetails.PhoneNumber = "(512) 323-1234";

				_expectedAddress = "700 Jeffrey Way, Suite 100, Round Rock, Texas 78665-1234, (512) 323-1234";

				_contactDetails.FormatUsingSeparator(", ").ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_street_and_city_are_empty__Should_start_with_county()
			{
				_contactDetails.Street = "";
				_contactDetails.City = "";
				_contactDetails.County = "Williamson";

				_expectedAddress = "Williamson County, Texas 78665-1234";
				_contactDetails.FormatUsingSeparator(", ").ShouldBeEqualTo(_expectedAddress);
			}
		}
	}
}