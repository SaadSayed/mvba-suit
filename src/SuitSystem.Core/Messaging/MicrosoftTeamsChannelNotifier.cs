using System;
using System.Linq;
using System.Security.Principal;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;


namespace SuitSystem.Core.Messaging
{
	public interface IMicrosoftTeamsChannelNotifier
	{
		void Notify(ChatChannel channel, string message, Exception exception, NotificationSeverity severity, params EnvironmentName[] reportingEnvironments);
		void PrivateMessage(string userEmail, string message, NotificationSeverity severity, EnvironmentName[] reportingEnvironments);
	}

	[UsedImplicitly]
	public class MicrosoftTeamsChannelNotifier : IMicrosoftTeamsChannelNotifier
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MicrosoftTeamsChannelNotifier(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void Notify(ChatChannel channel, string message, Exception exception, NotificationSeverity severity, params EnvironmentName[] reportingEnvironments)
		{
			var machineHipChatId = ChatUser.GetFor(Environment.MachineName);
			if (!(machineHipChatId is null))
			{
				// is a developer machine - email them instead					
				PrivateMessage(machineHipChatId.ImpactLoginName+"@mvbalaw.com", Environment.MachineName + " " + message, severity, new[] { EnvironmentName.Production, EnvironmentName.Development }.Concat(reportingEnvironments ?? Array.Empty<EnvironmentName>()).ToArray());
				return;
			}

			var user = WindowsIdentity.GetCurrent();
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			if (!(user is null))
			{
				var userName = user.Name;
				if (!userName.IsNullOrEmpty(true))
				{
					var userHipChatId = ChatUser.GetFor(userName);
					if (!(userHipChatId is null))
					{
						if (!(exception is null))
						{
							message += " -- " +exception;
						}
						// is a developer - email them instead					
						PrivateMessage(userHipChatId.ImpactLoginName+"@mvbalaw.com", message, severity, new[] { EnvironmentName.Production, EnvironmentName.Development }.Concat(reportingEnvironments ?? Array.Empty<EnvironmentName>()).ToArray());
						return;
					}
				}
			}

			try
			{
				var subject = GetSubject(message, exception);
				if (!EnvironmentExtensions.IsMatch(reportingEnvironments))
				{
					Console.WriteLine(severity + ": " + message);
					return;
				}

				
				_mediator.Send(new SendEmail.Request(new[] { channel.EmailAddress },
					"on " + Environment.MachineName + "> " + subject,
					_mediator.Send(new GetMachineNameLineForLog.Request()).Result + "original message:" + message + Environment.NewLine, severity, string.Empty)).Wait();
			}
			catch
			{
				Console.WriteLine(severity + ": " + message);
			}
		}

		private static string GetSubject(string message, Exception exception)
		{
			var messageText = message;
			if (!(exception is null))
			{
				var index = messageText.IndexOf("Exception:", StringComparison.CurrentCulture);
				if (index != -1)
				{
					messageText = messageText.Substring(0, index);
				}

				index = messageText.IndexOf(exception.Message, StringComparison.CurrentCulture);
				if (index == -1)
				{
					messageText += " -- exception message: " + exception.Message;
				}
			}

			if (messageText.Length > 100)
			{
				var index = messageText.IndexOf("Exception:", StringComparison.CurrentCulture);
				if (index != -1)
				{
					messageText = messageText.Substring(0, index);
				}
				else
				{
					messageText = messageText.Substring(0, 100) + "...";
				}
			}

			return messageText;
		}

		public void PrivateMessage(string userEmail, string message, NotificationSeverity severity, EnvironmentName[] reportingEnvironments)
		{
			try
			{
				if (!EnvironmentExtensions.IsMatch(reportingEnvironments))
				{
					Console.WriteLine(severity + ": " + message);
					return;
				}

				if (severity != NotificationSeverity.Error)
				{
					return;
				}

				var settings = _mediator.Send(new LoadEmailSettings.Request()).Result;
				if (!settings.Item2.IsValid)
				{
					return;
				}

				var uiTestName = _mediator.GetApplicationConfigurationSetting("UITestName");
				if (!string.IsNullOrEmpty(uiTestName))
				{
					message = "Caused by UI Test: " + uiTestName + Environment.NewLine + Environment.NewLine + message;
				}

				_mediator.Send(new SendEmail.Request(new[] { userEmail },
					"iMPACT error on your box",
					message, severity, null)).Wait();
			}
#pragma warning disable CS0168
			catch (Exception exception)
#pragma warning restore CS0168
			{
			}
		}

	}
}