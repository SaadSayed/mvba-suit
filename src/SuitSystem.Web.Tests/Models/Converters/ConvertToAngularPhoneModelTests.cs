using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToAngularPhoneModelTests
	{
		[TestFixture]
		public class When_asked_to_convert_String_to_PhoneModel : SubcutaneousIntegrationTestBase
		{
			private IMediator _mediator;

			protected override void Before_Each_Test()
			{
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_a_formatted_10_digit_phone_number_1()
			{
				const string phoneNumber = "(512) 781 - 5193";
				var phoneModel = _mediator.Send(new ConvertToAngularPhoneModel.Request(phoneNumber)).Result;
				phoneModel.Number.ShouldBeEqualTo("5127815193");
				phoneModel.Extension.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_formatted_10_digit_phone_number_2()
			{
				const string phoneNumber = "512- 781 - 5193";
				var phoneModel = _mediator.Send(new ConvertToAngularPhoneModel.Request(phoneNumber)).Result;
				phoneModel.Number.ShouldBeEqualTo("5127815193");
				phoneModel.Extension.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_more_than_one_formatted_10_digit_phone_numbers()
			{
				const string phoneNumber = "512- 781 - 5193 or (512) 781 - 4593";
				var phoneModel = _mediator.Send(new ConvertToAngularPhoneModel.Request(phoneNumber)).Result;
				phoneModel.Number.ShouldBeEqualTo("5127815193");
				phoneModel.Extension.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_formatted_10_digit_phone_number_with_one_extension()
			{
				const string phoneNumber = "(512) 781 - 5193 ext.1910";
				var phoneModel = _mediator.Send(new ConvertToAngularPhoneModel.Request(phoneNumber)).Result;
				phoneModel.Number.ShouldBeEqualTo("5127815193");
				phoneModel.Extension.ShouldBeEqualTo("1910");
			}

			[Test][Retry(2)]
			public void Given_a_formatted_10_digit_phone_number_with_two_extensions()
			{
				const string phoneNumber = "(512) 781 - 5193 ext.1910 or 1900";
				var phoneModel = _mediator.Send(new ConvertToAngularPhoneModel.Request(phoneNumber)).Result;
				phoneModel.Number.ShouldBeEqualTo("5127815193");
				phoneModel.Extension.ShouldBeEqualTo("1910");
			}
		}
	}
}