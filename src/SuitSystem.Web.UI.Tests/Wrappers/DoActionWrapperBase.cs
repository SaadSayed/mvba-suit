using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public abstract class DoActionWrapperBase
	{
		public IBrowserContext BrowserContext { get; private set; }

		public void SetBrowserContext(IBrowserContext browserContext)
		{
			BrowserContext = browserContext;
		}

		public void WaitForReactPageRenderToComplete()
		{
			BrowserContext.WaitForSpinnerToHide(60);
		}

		public void Wait(TimeSpan timeSpan)
		{
			new ManualResetEvent(false).WaitOne(timeSpan);
		}

		public void WaitUntil(Func<IBrowserContext, bool> func, string errorMessage = null)
		{
			BrowserContext.WaitUntil(func, errorMessage: errorMessage);
		}

		public bool HasMessage(string message, bool debug=false)
		{
			BrowserContext.WaitUntil(x =>
			{
				var messageText = MessageText;
				var errorLabels = ErrorLabels;

				if (debug)
				{
					Console.Error.WriteLine("message text:" + messageText);
					for (var i = 0; i < errorLabels.Count; i++)
					{
						Console.Error.WriteLine("error label " + (i + 1) + ": " + errorLabels[i]);
					}
				}

				return messageText.Contains(message) || errorLabels.Any(message.Contains);
			});
			return true;
		}

		public IBrowserContext get_success_message(string successMessage)
		{
			return BrowserContext.get_success_message_angular(successMessage);
		}

		public IBrowserContext get_error_message_react(string failureMessage)
		{
			return BrowserContext.get_error_message_react(failureMessage);
		}

		public void get_field_is_required_error_message(IHaveBasicInfo input)
		{
			var validationSpanId = "validationError_" + input.Id;
			BrowserContext.SpanWithId(validationSpanId).ShouldBeVisible();
			BrowserContext.SpanWithId(validationSpanId).ShouldContainText(" is required");
		}
		public void should_not_get_field_is_required_error_message(IHaveBasicInfo input)
		{
			var validationSpanId = "validationError_" + input.Id;
			BrowserContext.SpanWithId(validationSpanId).ShouldNotContainText(" is required");
		}

		public string MessageText => BrowserContext.DivWithId("message").Text();
        public IList<string> ErrorLabels => BrowserContext.SpansWithClassName("error-label").Select(x => (string)x.Text()).Select(x=>x.Replace(" is required","").Replace(".", "")).ToArray();
	}
}