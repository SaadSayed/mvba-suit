using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Web.Tests.Extensions
{
	[UsedImplicitly]
	public class NotificationExtensionTests
	{
		[TestFixture]
		public class When_asked_to_build_message
		{
			private string _message;
			private Notification _notification;
			private Operation _operation;
			private Alert _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_operation = Operation.Delete;
			}

			[Test][Retry(2)]
			public void Given_a_failure_notification_and_operation()
			{
				Test.Given(_notification)
					.When(Given_a_failure_notification_for_an_operation)
					.Should(Return_alert_with_error)
					.Should(Return_message_with_appropriate_message_text)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_success_notification_and_operation()
			{
				Test.Given(_notification)
					.When(Given_a_success_notification_for_an_operation)
					.Should(Return_alert_with_success)
					.Should(Return_message_with_appropriate_message_text)
					.Verify();
			}

			private void Given_a_failure_notification_for_an_operation()
			{
				_message = "Error";
				_notification = NotificationUtility.GetErrorNotification(_message);
				_result = _notification.BuildAlert<Case>(_operation);
			}

			private void Given_a_success_notification_for_an_operation()
			{
				_message = _operation.GetMessage(typeof(Case));
				_notification = NotificationUtility.GetSuccessNotification("Deleted");
				_result = _notification.BuildAlert<Case>(_operation);
			}

			private void Return_message_with_appropriate_message_text()
			{
				_result.Text.ShouldBeEqualTo(_message);
			}

			private void Return_alert_with_error()
			{
				_result.IsError();
			}

			private void Return_alert_with_success()
			{
				_result.IsSuccess();
			}
		}
	}
}