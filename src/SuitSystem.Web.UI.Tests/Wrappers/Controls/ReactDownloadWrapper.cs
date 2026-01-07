using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class ReactDownloadWrapper : IPageWrapper
    {
        private readonly HashSet<string> _filesBefore;
        private readonly Func<IBrowserContext, ReactNavigationControlWrapper> _getNavigationControl;
        private readonly Action<IBrowserContext> _optionalActionAfterClick;
        private readonly string _expectedPartialFileName;

        public ReactDownloadWrapper(IBrowserContext browserContext,
            Func<IBrowserContext, ReactNavigationControlWrapper> getNavigationControl,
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

        public ReactDownloadWrapper Click(int timeOutSeconds = 60)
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

            string file = null;
            try
            {
                BrowserContext.Trace("-- Waiting for file "+(_expectedPartialFileName is null ? "" : "with name containing " +_expectedPartialFileName)+" to appear in user's download directory");
                file = WaitForFileToAppearInUsersDownloadDirectory();
            }
            catch (FluentBrowserAutomation.TimeoutException)
            {
                BrowserContext.Trace("-- timed out");
                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    throw;
                }
            }

            if (!(file is null))
            {
                if (file.EndsWith(".docx"))
                {
                    VerifyFileIsValidZipFile(file);
                }

                try
                {
                    File.Delete(file);
                }
                catch
                {
                }
            }


            return this;
        }

        private static void VerifyFileIsValidZipFile(string file)
        {
            var entries = new List<string>();
            using (var stream = File.OpenRead(file))
            {
                using (var archive = new ZipArchive(stream))
                {
                    foreach (var entry in archive.Entries)
                    {
                        entries.Add(entry.Name);
                    }
                }
            }

            if (!entries.Contains("[Content_Types].xml"))
            {
                Assert.Fail("[Content_Types].xml not found in file: " + file+" -- "+entries.ToArray().CombineAsEnglishSentence());
            }
        }

        public static HashSet<string> GetFilesInUsersDownloadDirectory(string expectedPartialFileName)
        {
            var files = Directory
                .GetFiles(GetUserDownloadDir())
                .Where(x=>!x.EndsWith(".tmp")) // browser temp download name
                .Where(x=>!x.Contains("Unconfirmed"))
                .ToList();
            // BrowserTestBase.WriteToTestLog("User download folder contains: "+files.Join(Environment.NewLine));

            var filesInUsersDownloadDirectory = files // browser download placeholder
                .Where(x => expectedPartialFileName is null || x.Contains(expectedPartialFileName))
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

        [CanBeNull]
        private string WaitForFileToAppearInUsersDownloadDirectory()
        {
            var addedFiles = new List<string>();
            this.UiState(x => x.WaitUntil(y =>
            {
                if (EnvironmentExtensions.IsBuildServer())
                {
                    new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1));
                }

                // MessageQueueHelper.WaitForQueueToEmpty(x, MessagePriority.GenerateDocumentThatGoesBackToUserForDownload);
                var filesInUsersDownloadDirectory = GetFilesInUsersDownloadDirectory(_expectedPartialFileName);
                addedFiles = filesInUsersDownloadDirectory.Where(z => !_filesBefore.Contains(z)).ToList();
                return addedFiles.Any();
            }, EnvironmentExtensions.IsBuildServer() ? 60 : 1)); // automatic success on dev box b/c mp not running
            if (addedFiles.Any())
            {
                BrowserContext.Trace("-- found at least one new file in user's download directory");
                foreach (var file in addedFiles)
                {
                    BrowserContext.Trace("found file: " + file);
                    return file;
                }
            }
            else
            {
                if (EnvironmentExtensions.IsBuildServer())
                {
                    BrowserContext.Trace("-- found no new files in user's download directory");
                }
            }
            return null;
        }
    }
}