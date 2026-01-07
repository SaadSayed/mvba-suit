using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.Model.Extensions
{
	[UsedImplicitly]
	public class AddressLabelExtensionsTests
	{
		[TestFixture]
		public class When_asked_to_format_an_AddressLabel
		{
			private const string CommaSeparator = ", ";
			private AddressLabel _addressLabel;
			private string _expectedAddress;

			[SetUp]
			public void SetUp()
			{
				_addressLabel = new AddressLabel
				                {
					                Address = new ContactDetails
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
					                          },
					                Company = "Company",
					                HasCompany = true,
					                HasName = true,
					                Name = "Name"
				                };
			}

			[Test][Retry(2)]
			public void Given_Comma_separator_is_requested__Should_format_the_address_label_with_comma_delimiter()
			{
				_expectedAddress = string.Format("{1}{0}{2}{0}{3}", CommaSeparator, _addressLabel.Name, _addressLabel.Company, _addressLabel.Address.FormatUsingSeparator(CommaSeparator));
				_addressLabel.FormatUsingSeparator(CommaSeparator).ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_HasCompany_is_false__Should_format_the_address_label_without_company()
			{
				_addressLabel.HasCompany = false;
				_expectedAddress = string.Format("{1}{0}{2}", CommaSeparator, _addressLabel.Name, _addressLabel.Address.FormatUsingSeparator(CommaSeparator));
				_addressLabel.FormatUsingSeparator(CommaSeparator).ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_HasName_and_HasCompany_are_false__Should_format_the_address_label_without_name_and_company()
			{
				_addressLabel.HasName = false;
				_addressLabel.HasCompany = false;
				_expectedAddress = $"{_addressLabel.Address.FormatUsingSeparator(CommaSeparator)}";
				_addressLabel.FormatUsingSeparator(CommaSeparator).ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_HasName_is_false__Should_format_the_address_label_without_name()
			{
				_addressLabel.HasName = false;
				_expectedAddress = string.Format("{1}{0}{2}", CommaSeparator, _addressLabel.Company, _addressLabel.Address.FormatUsingSeparator(CommaSeparator));
				_addressLabel.FormatUsingSeparator(CommaSeparator).ShouldBeEqualTo(_expectedAddress);
			}

			[Test][Retry(2)]
			public void Given_ToLetterAddress_is_requested__Should_format_the_address_label_with_NewLine_delimiter()
			{
				_expectedAddress = string.Format("{1}{0}{2}{0}{3}", System.Environment.NewLine, _addressLabel.Name, _addressLabel.Company, _addressLabel.Address.ToLetterAddress());
				_addressLabel.ToLetterAddress().ShouldBeEqualTo(_expectedAddress);
			}
		}
	}
}