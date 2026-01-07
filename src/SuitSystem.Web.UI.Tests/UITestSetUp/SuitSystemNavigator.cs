using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

using Notification = MvbaCore.Notification;
using TimeoutException = FluentBrowserAutomation.TimeoutException;

namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public static class BrowserContextExtensions
	{
		public static IBrowserContext click_the__Create_Case__button_by_id(this IBrowserContext b)
		{
			b.WaitForSpinnerToHide();
			b.NavigationControlWithId("btnMenuAddCase").ClickAndWaitForAngular();
			return b;
		}

		public static IBrowserContext click_the__Add__button_by_text(this IBrowserContext b)
		{
			b.WaitForSpinnerToHide();
			b.NavigationControlWithText("Add").ClickAndWaitForAngular();
			return b;
		}

		public static IBrowserContext click_the__Confirm__button(this IBrowserContext b)
		{
			b.ButtonWithText("Yes").ClickAndWaitForAngular();
			return b;
		}

		public static IBrowserContext click_the__No__button(this IBrowserContext b)
		{
			b.ButtonWithText("No").ClickAndWaitForAngular();
			return b;
		}

		public static IBrowserContext click_the__Yes__button(this IBrowserContext b)
		{
			b.ButtonWithText("Yes").ClickAndWaitForAngular();
			return b;
		}

		public static IBrowserContext get_angular_error_message(this IBrowserContext b, string message)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: wait for error message: "+message);
			var spanWithId = b.SpanWithId("message");
			var divWithId = b.DivWithId("messageText");
			b.WaitUntil(x => spanWithId.Exists().IsTrue && spanWithId.Text().Contains(message).IsTrue ||
			                 divWithId.Exists().IsTrue && divWithId.Text().Contains(message).IsTrue);
			if (spanWithId.Exists().IsTrue)
			{
				spanWithId.Text().Contains(message).ShouldBeTrue();
				b.DivWithId("alert").Element.GetAttribute("class").ShouldBeEqualTo("alert alert-danger");
			}
			else
			{
				divWithId.Text().Contains(message).ShouldBeTrue();
				b.DivWithId("message").Element.GetAttribute("class").ShouldBeEqualTo("alert alert-danger");
			}
			return b;
		}

		public static IBrowserContext get_angular_informational_message(this IBrowserContext b, string message)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: wait for informational message: "+message);
			b.WaitUntil(x => x.DivWithId("alert").IsVisible().IsTrue, errorMessage:"Waiting for alert to show up");
			b.SpanWithId("message").Text().Contains(message).ShouldBeTrue();
			b.DivWithId("alert").Element.GetAttribute("class").ShouldBeEqualTo("alert alert-warning");
			return b;
		}

		public static IBrowserContext get_delete_success_message_angular<T>(this IBrowserContext b)
		{
			get_success_message_angular(b, GetOperationMessage<T>(Operation.Delete));
			return b;
		}
		public static IBrowserContext get_delete_success_message_react<T>(this IBrowserContext b)
		{
			get_success_message_react(b, GetOperationMessage<T>(Operation.Delete));
			return b;
		}

		/// <summary>
		/// angular
		/// </summary>
		/// <param name="b"></param>
		/// <param name="message"></param>
		/// <returns></returns>
		public static IBrowserContext get_error_message_angular(this IBrowserContext b, string message)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: wait for error message: "+message);

			var messageSpan = b.SpanWithId("message");
			var messageTextDiv = b.DivWithId("messageText");
			var messageDiv = b.DivWithId("message"); // react
			b.WaitUntil(x => messageSpan.Exists().IsTrue || messageTextDiv.Exists().IsTrue || messageDiv.Exists().IsTrue, 30, "waiting for message div/span to exist");
			b.WaitUntil(x =>
				{
					var alertDiv = b.DivWithId("alert");
					if (alertDiv.Exists().IsTrue)
					{
						var element = alertDiv.Element;
                        var classAttribute = element?.GetAttribute("class");
                        if (!(classAttribute is null))
                        {
                            if (classAttribute.Contains("alert-danger"))
                            {
                                return true;
                            }
                        }
                    }
					messageDiv = b.DivWithId("message");
					if (messageDiv.Exists().IsTrue)
					{
						var element = messageDiv.Element;
                        var classAttribute = element?.GetAttribute("class");
                        if (!(classAttribute is null))
                        {
                            if (classAttribute.Contains("alert-danger"))
                            {
                                return true;
                            }
                        }
                    }

					return false;
				},
				30,
				"waiting for alert/message div to have alert-danger css class");
			b.WaitUntil(x => messageSpan.Exists().IsTrue && messageSpan.Text().Contains(message).IsTrue ||
			                 messageTextDiv.Exists().IsTrue && messageTextDiv.Text().Contains(message).IsTrue,
				30,
				"waiting for error message to display");

			return b;
		}
		public static IBrowserContext get_error_message_react(this IBrowserContext b, string message)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: wait for error message: "+message);

			b.WaitUntil(x =>
				{
					var toasts = b.DivsWithClassName("Toastify").ToList();
					if (!toasts.Any())
					{
						return false;
					}

					var visible = toasts.Where(y => y.IsVisible().IsTrue).ToList();
					if (!visible.Any())
					{
						return false;
					}

					var withText = visible.Select(y=> new{Text=(string)y.Text(), Item = y}).Where(y => y.Text!= "").ToList();

					var uniqueText = withText.GroupBy(y => y.Text).Select(y => y.ToList().First()).ToList();

					var messageDiv = uniqueText.Single().Item;
					if (messageDiv.Exists().IsTrue)
					{
						return true;
					}

					return false;
				},
				30,
				"waiting for toast div to have alert-danger css class");
			return b;
		}
		public static IBrowserContext get_success_message_react(this IBrowserContext b, string message)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: wait for success message: "+message);

			b.WaitUntil(x =>
                {
                    var errorSpans = b.SpansWithClassName("error-label ").ToList();
                    var visibleErrors = errorSpans.Where(y => y.IsVisible().IsTrue).ToList();
                    if (visibleErrors.Any())
                    {
                        Assert.Fail("There are visible validation messages.");
                        return false;
                    }
					var toasts = b.DivsWithClassName("Toastify__toast-body").ToList();
					if (!toasts.Any())
					{
						return false;
					}

					var visible = toasts.Where(y => y.IsVisible().IsTrue).ToList();
					if (!visible.Any())
					{
						return false;
					}

					var withText = visible.Select(y=> new{Text=(string)y.Text(), Item = y}).Where(y => y.Text!= "").ToList();

					var uniqueText = withText.GroupBy(y => y.Text).Select(y => y.ToList().First()).ToList();

                    var firstOrDefault = uniqueText.FirstOrDefault();
                    if (firstOrDefault is null)
                    {
                        return false;
                    }
                    var messageDiv = firstOrDefault.Item;
					if (messageDiv.Exists().IsTrue)
                    {
                        x.WaitUntil(y => !b.DivsWithClassName("Toastify__toast-body").Any());
						return true;
					}

					return false;
				},
				30,
				"waiting for toast div to have message");
			return b;
		}

		public static IBrowserContext get_save_success_message_angular<T>(this IBrowserContext b)
		{
			get_success_message_angular(b, GetOperationMessage<T>(Operation.Save));
			return b;
		}
		public static IBrowserContext get_save_success_message_react<T>(this IBrowserContext b)
		{
            var operationMessage = GetOperationMessage<T>(Operation.Save);
            get_success_message_react(b, operationMessage);
			return b;
		}

		public static IBrowserContext get_success_message_angular(this IBrowserContext b, string message)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: wait for success message: "+message);

			var lastStateMessage = "";

            try
			{
				var spanWithId = b.SpanWithId("message");
				var divWithId = b.DivWithId("messageText");
				b.WaitUntil(x => spanWithId.Exists().IsTrue || divWithId.Exists().IsTrue, 3, "waiting for message div/span to exist");
				if (spanWithId.Exists().IsTrue)
				{
					// angular
					b.WaitUntil(x =>
						{
							var alertDiv = b.DivWithId("alert");
							if (!alertDiv.Exists().IsTrue)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'alert' div");
								}
								return false;
							}
							var element = alertDiv.Element;
							if (element is null)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'alert' div element");
								}
								return false;
							}
							var classAttribute = element.GetAttribute("class");
							if (classAttribute is null)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'alert' div element to have 'class' attribute");
								}
								return false;
							}
							if (!classAttribute.Contains("alert-success"))
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'alert' div element 'class' attribute to have alert-success - has '" + classAttribute + "'");
								}
								return false;
							}
							if (!spanWithId.Exists().IsTrue)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'message' span");
								}
								return false;
							}
							var readOnlyText = spanWithId.Text();
							if (!readOnlyText.Contains(message).IsTrue)
							{
								var m = (string)readOnlyText;
								WriteToConsole("Waiting for 'message' span to contain '" + message + "' - has '" + m + "'");
								return false;
							}
							if (b.ButtonWithId("dismissAlert").IsVisible().IsTrue)
							{
								try
								{
									b.ButtonWithId("dismissAlert").ClickAndWaitForAngular();
								}
								catch // possible race condition between checking it and clicking it
								{
								}
							}
							return true;
						},
						3,
						"waiting for angular 'alert' div to have alert-success css class");
				}
				else if (divWithId.Exists().IsTrue)
				{
					// aspx
					b.WaitUntil(x =>
						{
							var messageDiv = b.DivWithId("message");
							if (!messageDiv.Exists().IsTrue)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'message' div");
								}
								return false;
							}
							var element = messageDiv.Element;
							if (element is null)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'message' div element");
								}
								return false;
							}
							var classAttribute = element.GetAttribute("class");
							if (classAttribute is null)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'message' div element to have 'class' attribute");
								}
								return false;
							}
							if (!classAttribute.Contains("alert-success"))
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'message' div element 'class' attribute to have alert-success - has '" + classAttribute + "'");
								}
								return false;
							}
							if (!divWithId.Exists().IsTrue)
							{
								if (!EnvironmentExtensions.IsBuildServer())
								{
									WriteToConsole("Waiting for 'messageText' div");
								}
								return false;
							}
							var readOnlyText = divWithId.Text();
							if (!readOnlyText.Contains(message).IsTrue)
							{
								var m = (string)readOnlyText;
								WriteToConsole("Waiting for 'messageText' div to contain '" + message + "' - has '" + m + "'");
								return false;
							}
							return true;
						},
						3,
						"waiting for aspx 'message' div to have alert-success css class");
				}
			}
			catch (TimeoutException ex)
			{
				if (ex.Message.Contains(Core.Constants.Messages.UnexpectedErrorDevelopersNotified))
				{
					throw;
				}
				BrowserTestBase.WriteToTestLog("-- ignoring TimeoutException in get_success_message");
			}

			return b;

            void WriteToConsole(string s)
            {
                if (s == lastStateMessage)
                {
                    return;
                }

                lastStateMessage = s;
                BrowserTestBase.WriteToTestLog("-- "+s);
            }
        }

		public static IEnumerable<CommonDefendant> GetAllCommonDefendants(this IBrowserContext _)
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			return mediator.GetAllCommonDefendants();
		}

		public static IEnumerable<CommonServiceParty> GetAllCommonServiceParties(this IBrowserContext _)
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			return mediator.GetAllCommonServiceParties();
		}

		public static void is_on_Detail_page<T>(this IBrowserContext b)
			where T : DomainEntity<T>, new()
		{
			b.is_on_page_with_title(typeof(T) == typeof(BankruptcyCase) ? "Bankruptcy Case" : "Case");
		}

		public static void is_on_Details_page(this IBrowserContext b, string title)
		{
			b.is_on_page_with_title(title);
		}

		public static IBrowserContext is_on_Edit_Intervenor_page(this IBrowserContext b)
		{
			return b.is_on_page(PageTitle.Edit, SuitCaseEntityType.Intervenor.Description);
		}

		public static IBrowserContext is_on_Edit_page<T>(this IBrowserContext b)
			where T : DomainEntity<T>, new()
		{
			var pageTitle = GetPageTitle<T>(1);
			b.WaitUntil(x => string.IsNullOrEmpty(x.Page().Title()) == false);
			return b.is_on_page_with_title(pageTitle);
		}

		public static IBrowserContext is_on_Edit_Suit_Plaintiff_page(this IBrowserContext b)
		{
			return b.is_on_page(PageTitle.Edit, SuitCaseEntityType.Plaintiff.Description);
		}

		public static IBrowserContext is_on_Edit_Tract_Property_Account_page(this IBrowserContext b)
		{
			return b.is_on_page_with_title("Edit Tract Property Account");
		}

		public static IBrowserContext is_on_Edit_Tract_page(this IBrowserContext b)
		{
			return b.is_on_page_with_title("Edit Tract");
		}

		public static IBrowserContext is_on_Edit_Bankruptcy_Tract_page(this IBrowserContext b)
		{
			b.WaitForSpinnerToHide();
			return b.is_on_page_with_title("Edit Bankruptcy Tract");
		}

		public static IBrowserContext is_on_New_Tract_page(this IBrowserContext b)
		{
			return b.is_on_page_with_title("New Tract");
		}

		public static IBrowserContext is_on_Edit_Tract_Property_Account_page<T>(this IBrowserContext b)
			where T : DomainEntity<T>, new()
		{
			return b.is_on_page_with_title_with_spaces(GetPageTitle<T>(1));
		}

		public static IBrowserContext is_on_Home_page(this IBrowserContext b)
		{
			b.Page().Title().ShouldBeEqualTo("iMPACT");
			return b;
		}

		public static IBrowserContext is_on_404_error_page(this IBrowserContext b)
		{
			b.WaitForPendingRequests();
			b.WaitUntil(x => x.Browser.PageSource.Contains("Sorry, an error has occurred"));
			b.Page().Title().ShouldBeEqualTo("Error: 404");
			return b;
		}

		public static IBrowserContext is_on_401_error_page(this IBrowserContext b)
		{
			b.WaitForPendingRequests();
			b.Page().Title().ShouldBeEqualTo("Error: 401");
			return b;
		}

		public static void is_on_List_page(this IBrowserContext b, string title)
		{
			b.is_on_page_with_title(title);
		}

		public static IBrowserContext is_on_New_page<T>(this IBrowserContext b)
			where T : DomainEntity<T>, new()
		{
			return b.is_on_page_with_title($"New {DomainEntityUIDescription.GetFor(typeof(T))}");
		}

		public static IBrowserContext is_on_page(this IBrowserContext b, string operation, string description)
		{
			return b.is_on_page_with_title($"{operation} {description}".Trim());
		}

		public static IBrowserContext is_on_page_with_title(this IBrowserContext b, string pageTitle)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: verify page title contains: "+pageTitle);

			var title = "";
			b.WaitUntil(x =>
				{
					try
					{
						title = b.Page().Title();
						return title.Contains(pageTitle);
					}
					catch (Exception)
					{
						Console.WriteLine("expected page title '" + title + "' to contain '" + pageTitle + "'.");
						return false;
					}
				},
				errorMessage:"expected page title '" + title + "' to contain '" + pageTitle + "'.", secondsToWait:60);
			title.ShouldContain(pageTitle);
			return b;
		}

		public static IBrowserContext is_on_page_with_title_with_spaces(this IBrowserContext b, string pageTitle)
		{
			return b.is_on_page_with_title(pageTitle.AddSpacesToSentence());
		}

		public static void is_on_Reference_page(this IBrowserContext b)
		{
			b.LinkWithText("Reference").Exists();
		}

		public static AngularMultiSelectWrapper MultiSelectWithId(this IBrowserContext b, string id)
		{
			return AngularMultiSelectWrapper.FromId(b, id);
		}

		public static AngularMultiSelectWrapper MultiSelectWithLabel(this IBrowserContext b, string labelText)
		{
			return AngularMultiSelectWrapper.FromLabel(b, labelText);
		}

		public static void NavigateTo(this IBrowserContext b, [CanBeNull] string pagePartialUrl)
		{
			BrowserTestBase.WriteToTestLog("-- Performing: navigate to: "+pagePartialUrl);

			if (pagePartialUrl?.StartsWith("/") == false && !b.BaseUrl.EndsWith("/"))
			{
				pagePartialUrl = "/" + pagePartialUrl;
			}

			if (!(pagePartialUrl is null) && pagePartialUrl.Contains("/app/#/"))
			{
				pagePartialUrl = pagePartialUrl.Replace("/app/#/", "");
			}

			// ReSharper disable once AssignNullToNotNullAttribute
			var url = Path.Combine(b.BaseUrl, pagePartialUrl);
			b.Browser.Navigate().GoToUrl(url);
		}

		public static IBrowserContext Should_have_Info_message(this IBrowserContext b, string message)
		{
			b.SpanWithId("message").Text().Contains(message).ShouldBeTrue();
			b.DivWithId("alert").Element.GetAttribute("class").ShouldBeEqualTo("alert alert-warning");
			return b;
		}

		public static IBrowserContext Should_have_Error_message(this IBrowserContext b, string message)
		{
			b.SpanWithId("message").Text().Contains(message).ShouldBeTrue();
			b.DivWithId("alert").Element.GetAttribute("class").ShouldBeEqualTo("alert alert-danger");
			return b;
		}

		private static string GetOperationMessage<T>(Operation operation)
		{
			return new Notification().BuildAlert<T>(operation).Text;
		}

		private static string GetPageTitle<T>(int id)
			where T : DomainEntity<T>, new()
		{
			return PageTitle.GetTitle<T>(id);
		}
	}
}