using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Common;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class AngularDownloadWrapper : IPageWrapper
	{
		private readonly HashSet<string> _filesBefore;
		private readonly Func<IBrowserContext, AngularNavigationControlWrapper> _getNavigationControl;
		private readonly Action<IBrowserContext> _optionalActionAfterClick;
		private readonly string _expectedPartialFileName;

		public AngularDownloadWrapper(IBrowserContext browserContext,
			Func<IBrowserContext, AngularNavigationControlWrapper> getNavigationControl,
			string expectedPartialFileName,
			Action<IBrowserContext> optionalActionAfterClick = null)
		{
			BrowserContext = browserContext;
			_getNavigationControl = getNavigationControl;
			_optionalActionAfterClick = optionalActionAfterClick;
			_expectedPartialFileName = expectedPartialFileName;
			_filesBefore = GetFilesInUsersDownloadDirectory(expectedPartialFileName);
		}

		public IBrowserContext BrowserContext { get; }

		public AngularDownloadWrapper Click(int timeOutSeconds = 60)
		{
			this.UiState(
				x => _getNavigationControl(x).Click((int)new TimeSpan(0, 0, 0, timeOutSeconds).TotalMilliseconds)
			);

			if (!(_optionalActionAfterClick is null))
			{
				this.UiState("optional action after click",
					x => _optionalActionAfterClick(x)
				);
			}

			try
			{
				BrowserContext.Trace("-- Waiting for file "+(_expectedPartialFileName is null ? "" : "with name containing " +_expectedPartialFileName)+" to appear in user's download directory");
				WaitForFileToAppearInUsersDownloadDirectory();
			}
			catch (FluentBrowserAutomation.TimeoutException)
			{
				BrowserContext.Trace("-- timed out");
				if (!EnvironmentExtensions.IsProgrammerBox())
				{
					throw;
				}
			}

			return this;
		}

        public static HashSet<string> GetFilesInUsersDownloadDirectory(string expectedPartialFileName)
        {
            var files = Directory
                .GetFiles(GetUserDownloadDir())
                .Where(x=>!x.EndsWith(".tmp")) // browser temp download name
                .Where(x=>!x.Contains("Unconfirmed"))
                .ToList();

            var filesInUsersDownloadDirectory = files // browser download placeholder
                .Where(x=>expectedPartialFileName is null || x.Contains(expectedPartialFileName))
                .ToHashSet();
            // BrowserTestBase.WriteToTestLog("User download folder contains: " + filesInUsersDownloadDirectory.Join(Environment.NewLine));
            return filesInUsersDownloadDirectory;
        }

        public static string GetUserDownloadDir()
		{
			var userDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
			var userDownloadDir = Path.Combine(userDir, "Downloads");
            BrowserTestBase.WriteToTestLog("User download folder is: "+ userDownloadDir);
			return userDownloadDir;
		}

		private void WaitForFileToAppearInUsersDownloadDirectory()
		{
			var addedFiles = new List<string>();
			this.UiState(x => x.WaitUntil(y =>
			{
				var filesInUsersDownloadDirectory = GetFilesInUsersDownloadDirectory(_expectedPartialFileName);
				addedFiles = filesInUsersDownloadDirectory.Where(z => !_filesBefore.Contains(z)).ToList();
				return addedFiles.Any();
			}, 60));
			if (addedFiles.Any())
			{
				BrowserContext.Trace("-- found at least one new file in user's download directory");
				foreach (var file in addedFiles)
				{
					BrowserContext.Trace("found file: " + file);
					try
					{
						File.Delete(file);
					}
					catch
					{
					}
				}
			}
			else
			{
				BrowserContext.Trace("-- found no new files in user's download directory");
			}
		}
	}
}