using System;
using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public static class MessageQueueHelper
	{
		public static void WaitForQueueToEmpty(IPageWrapper page)
		{
			if (EnvironmentExtensions.IsBuildServer())
			{
				var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
				// ReSharper disable once AssignNullToNotNullAttribute
				page.UiState(x => x.WaitUntil(y => !ravenDbMessageRepository.GetNextIgnoreRunAfter().Any()));
			}
		}

		public static void WaitForQueueToEmpty(IBrowserContext context)
		{
			WaitForQueueToEmpty(context, new MessagePriority[]{});
		}

		public static void WaitForQueueToEmpty(IBrowserContext context, params MessagePriority[] additionalMessagePriorityTypes)
		{
			if (EnvironmentExtensions.IsBuildServer())
			{
				var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
                // ReSharper disable once AssignNullToNotNullAttribute
                var messagePriorities = new[]
                {
                    MessagePriority.MediatRFast
                }.Concat(additionalMessagePriorityTypes).ToArray();
				context.WaitUntil(y => !ravenDbMessageRepository.GetNextIgnoreRunAfter(messagePriorities).Any(), secondsToWait: (int)TimeSpan.FromMinutes(3).TotalSeconds);
			}
			else if (EnvironmentExtensions.IsProgrammerBox())
			{
				Subcutaneous.ProcessMessages(additionalMessagePriorityTypes);
			}
		}
	}
}