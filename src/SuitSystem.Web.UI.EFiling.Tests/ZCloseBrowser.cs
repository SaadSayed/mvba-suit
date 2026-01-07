using System;
using System.IO;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium.Chrome;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Web.UI.Tests.UITestSetUp;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Web.UI.EFiling.Tests
{
	[AttributeUsage(AttributeTargets.Method)]
	public class TestSuiteTearDownAttribute : Attribute
	{
	}

	[UsedImplicitly]
	public class ZCloseBrowser
	{
		[TestFixture]
		public class When_asked_to_close_the_browsers : BrowserTestBase
		{
			private static void DeleteMessageFiles(string messageDirectory)
			{
				var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
				var messages = ravenDbMessageRepository.GetNextIgnoreRunAfter().ToList();
				while (messages.Any())
				{
					foreach (var message in messages)
					{
						ravenDbMessageRepository.Delete(message);
					}

					messages = ravenDbMessageRepository.GetNextIgnoreRunAfter().ToList();
				}

// ReSharper disable once AssignNullToNotNullAttribute
				var files = Directory.GetFiles(messageDirectory, "*" + Core.Messaging.Constants.MessageHeaderFileExtension);
				foreach (var file in files)
				{
					File.Delete(file);
				}

				// ReSharper disable once AssignNullToNotNullAttribute
				files = Directory.GetFiles(messageDirectory, "*" + Core.Messaging.Constants.MessageDataFileExtension);
				foreach (var file in files)
				{
					File.Delete(file);
				}
			}

			[Test][Retry(2)]
			[TestSuiteTearDown]
			public void Should_close_all_the_browsers()
			{
				var th = new Thread(With.Browser<ChromeDriver>().CloseBrowser);
				th.Start();
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(250));
				for (var i = 0; i < 100; i++)
				{
					new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(100));
					if (!th.IsAlive)
					{
						Console.WriteLine("Thread completed");
						break;
					}
				}

				UI.Tests.UITestSetUp.ZCloseBrowser.When_asked_to_close_the_browsers.KillProcesses("iexplore");
				UI.Tests.UITestSetUp.ZCloseBrowser.When_asked_to_close_the_browsers.KillProcesses("firefox");
				UI.Tests.UITestSetUp.ZCloseBrowser.When_asked_to_close_the_browsers.KillProcesses("chromedriver");

				var messageDirectory = PathUtility.SuitMessages;
				// use this to verify that messages don't contain bad data. messages must be processed before the case, etc. are deleted.

				DeleteMessageFiles(messageDirectory);
				if (EnvironmentExtensions.IsBuildServer() && !AnyFailures)
				{
					// ReSharper disable AssignNullToNotNullAttribute
					DeleteMessageFiles(Path.Combine(messageDirectory, "Errors"));
					DeleteMessageFiles(Path.Combine(messageDirectory, "Archive"));
					// ReSharper restore AssignNullToNotNullAttribute
				}

				WriteTimingTotals();
			}
		}
	}
}