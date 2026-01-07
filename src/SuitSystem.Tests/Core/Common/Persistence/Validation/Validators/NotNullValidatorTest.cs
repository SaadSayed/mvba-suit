using System.Linq;

using FluentAssert;

using MvbaCore;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Tests.Core.Common.Persistence.Validation.Validators
{
	public class NotNullValidatorTest
	{
		[TestFixture]
		public class When_asked_to_validate
		{
			private const string Input = null;
			private const string ItemDescription = "The Item";
			private const string MethodName = "Foo.Save";

			private NotNullValidator _notNullValidator;

			[SetUp]
			public void BeforeEachTest()
			{
				_notNullValidator = new RhinoAutoMocker<NotNullValidator>().ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Should_return_a_message_containing_the_provided_itemDescription_if_the_item_is_null()
			{
				var notification = _notNullValidator.Validate(Input, ItemDescription, MethodName);
				notification.Messages.First().Message.ShouldContain(ItemDescription);
			}

			[Test][Retry(2)]
			public void Should_return_a_message_containing_the_provided_methodName_if_the_item_is_null()
			{
				var notification = _notNullValidator.Validate(Input, ItemDescription, MethodName);
				notification.Messages.First().Message.ShouldContain(MethodName);
			}

			[Test][Retry(2)]
			public void Should_return_a_message_with_NotificationSeverity_of_Error_if_the_item_is_null()
			{
				var notification = _notNullValidator.Validate(Input, ItemDescription, MethodName);
				notification.Messages.First().Severity.ShouldBeEqualTo(NotificationSeverity.Error);
			}

			[Test][Retry(2)]
			public void Should_return_a_notification_that_IsValid_if_the_item_is_not_null()
			{
				var notification = _notNullValidator.Validate("", ItemDescription, MethodName);
				notification.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_notification_that_has_messages_if_the_item_is_null()
			{
				var notification = _notNullValidator.Validate(Input, ItemDescription, MethodName);
				notification.IsValid.ShouldBeFalse();
			}
		}
	}
}