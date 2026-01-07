using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public class AttorneyConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Business_Attorney_to_Attorney : SubcutaneousIntegrationTestBase
		{
			private Attorney _attorney;
			private ConvertToAttorneyModelForTemplates _converter;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_attorney = new Attorney
				{
					Office = new Office
					{
						MailingAddress = new Address
						{
							Street = "123 Main st",
							City = "Round Rock",
							State = State.Texas
						}
					}
				};
				_converter = IoCUtility.GetInstance<ConvertToAttorneyModelForTemplates>();
			}

			[Test][Retry(2)]
			public void Should_return_with_Address_populated()
			{
				var result = _converter.Convert(_attorney, null, false);
				result.Address.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_with_BarNumber_populated()
			{
				const string barNumber = "012ABC";
				_attorney.BarNumber = barNumber;
				var result = _converter.Convert(_attorney, null, false);
				result.BarNumber.ShouldBeEqualTo(barNumber);
			}

			[Test][Retry(2)]
			public void Should_return_with_FirmName_populated()
			{
				var result = _converter.Convert(_attorney, null, false);
				result.FirmName.ShouldBeEqualTo(SystemDefaults.CompanyName);
			}

			[Test][Retry(2)]
			public void Should_return_with_HasSignatureFont_false_if_SignatureFont_Is_Not_populated()
			{
				_attorney.SignatureFont = "";
				var result = _converter.Convert(_attorney, null, false);
				result.HasSignatureFont.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_with_HasSignatureFont_true_if_SignatureFont_Is_populated()
			{
				const string font = "A";
				_attorney.SignatureFont = font;
				var result = _converter.Convert(_attorney, null, false);
				result.HasSignatureFont.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_with_Name_populated()
			{
				const string name = "John Smith";
				_attorney.Name = name;
				var result = _converter.Convert(_attorney, null, false);
				result.Name.ShouldBeEqualTo(name);
			}

			[Test][Retry(2)]
			public void Should_return_with_PartiesRepresented_populated()
			{
				var result = _converter.Convert(_attorney, null, false);
				result.PartiesRepresented.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_with_ServiceContactEmail_null_and_HasServiceContactEmail_set_to_false_if_attorney_EFileTexasServiceContactEmail_is__Yes()
			{
				const string email = "Yes";
				_attorney.EFileTexasServiceContactEmail = email;
				var result = _converter.Convert(_attorney, null, false);
				result.ServiceContactEmail.ShouldBeNull();
				result.HasServiceContactEmail.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_with_ServiceContactEmail_null_and_HasServiceContactEmail_set_to_false_if_attorney_EFileTexasServiceContactEmail_is__null()
			{
				const string email = null;
				_attorney.EFileTexasServiceContactEmail = email;
				var result = _converter.Convert(_attorney, null, false);
				result.ServiceContactEmail.ShouldBeNull();
				result.HasServiceContactEmail.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_with_ServiceContactEmail_populated_and_HasServiceContactEmail_set_to_true_if_attorney_EFileTexasServiceContactEmail_is_not__Yes()
			{
				const string email = "foo@mvbalaw.com";
				_attorney.EFileTexasServiceContactEmail = email;
				var result = _converter.Convert(_attorney, null, false);
				result.ServiceContactEmail.ShouldBeEqualTo(email);
				result.HasServiceContactEmail.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_with_SignatureEmail_populated_from_SignatureEmail()
			{
				const string signatureEmail = "a@b.com";
				_attorney.SignatureEmail = signatureEmail;
				var result = _converter.Convert(_attorney, null, false);
				result.SignatureEmail.ShouldBeEqualTo(signatureEmail);
			}

			[Test][Retry(2)]
			public void Should_return_with_SignatureFont_populated()
			{
				const string font = "A";
				_attorney.SignatureFont = font;
				var result = _converter.Convert(_attorney, null, false);
				result.SignatureFont.ShouldBeEqualTo(font);
			}

			[Test][Retry(2)]
			public void Should_return_with_SignatureName_populated_from_Name_if_Signature_is_null()
			{
				const string name = "John Smith, Jr.";
				_attorney.Name = name;
                // ReSharper disable once AssignNullToNotNullAttribute
                _attorney.Signature = null;
				var result = _converter.Convert(_attorney, null, false);
				result.SignatureName.ShouldBeEqualTo(name);
			}

			[Test][Retry(2)]
			public void Should_return_with_SignatureName_populated_from_Signature_if_not_null()
			{
				const string name = "John Smith, Jr.";
				_attorney.Signature = name;
				var result = _converter.Convert(_attorney, null, false);
				result.SignatureName.ShouldBeEqualTo(name);
			}
		}
	}
}