using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using OpenQA.Selenium.Chrome;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

using PathUtility = SuitSystem.Tests.Core.Common.PathUtility;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public static class Start
    {
        public static void RemoveUiTestNameFromWebConfig()
        {
            var webConfigFileName = PathUtility.FindFileInDirectory("web.config", "SuitSystem.Web");
            var webConfigLines = File.ReadAllText(webConfigFileName).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(x => !x.TrimStart().StartsWith("<add key=\"UITestName"))
                .ToList();
            File.WriteAllLines(webConfigFileName, webConfigLines);
        }

        private static void SetUiTestNameInWebConfig()
        {
            var stackTrace = new StackTrace().ToString()
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.StartsWith("at SuitSystem."))
                .ToList();
            var uiTestName = stackTrace.Last().Substring(3);

            var webConfigFileName = PathUtility.FindFileInDirectory("web.config", "SuitSystem.Web");
            var webConfigLines = File.ReadAllText(webConfigFileName).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(x => !x.TrimStart().StartsWith("<add key=\"UITestName"))
                .ToList();
            var prefix = webConfigLines.TakeWhile(x => !x.TrimStart().StartsWith("<appSettings>")).ToList();
            prefix.Add(webConfigLines[prefix.Count]);
            var suffix = webConfigLines.Skip(prefix.Count).ToList();
            prefix.Add($"<add key=\"UITestName\" value=\"{uiTestName}\" />");
            try
            {
                File.WriteAllLines(webConfigFileName, prefix.Concat(suffix));
            }
            catch (IOException exception)
            {
                if (!exception.Message.Contains("being used by another process"))
                {
                    throw;
                }

                new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(5));
                File.WriteAllLines(webConfigFileName, prefix.Concat(suffix));
            }
        }

        // ReSharper disable once MemberCanBeMadeStatic.Global

        public static BrowserContext GetBrowserContext()
        {
            BrowserContext browserContext;
            // if (EnvironmentExtensions.IsProgrammerBox() && string.Equals(Environment.MachineName, "csheppard", StringComparison.CurrentCultureIgnoreCase))
            // {
            //     browserContext = With.Browser<EdgeDriver>(BrowserTestBase.BaseUrl);
            // }
            // else
            {
                browserContext = With.Browser<ChromeDriver>(BrowserTestBase.BaseUrl);
            }

            browserContext.Browser.Manage().Window.Size = new Size(1280, 768);
            return browserContext;
        }

        public static HomePageWrapper OnHomePage()
        {
            SetUiTestNameInWebConfig();
            var browserContext = GetBrowserContext();
            browserContext.Browser.Navigate().Refresh();
            browserContext.WaitForSpinnerToHide(60);
            BrowserTestBase.BrowserContext = browserContext;
            return new HomePageWrapper(browserContext);
        }

        internal static WorkingSetListWrapper OnMyWorkingSetsPage()
        {
            return OnHomePage()
                .Menu()
                .WorkingSets();
        }

        public static BankruptcyCaseNewPageWrapper OnTheNewBankruptcyPage(string caseNumber = null)
        {
            var bankruptcyCaseNewPageWrapper = OnHomePage().Menu().Bankruptcy().AddNewBankruptcyCase();
            if (!(caseNumber is null))
            {
                bankruptcyCaseNewPageWrapper.CaseNumber = caseNumber;
            }

            return bankruptcyCaseNewPageWrapper;
        }

        public static BankruptcyCaseSearchPageWrapper OnTheSearchBankruptciesPage()
        {
            return OnHomePage().Menu().SearchBankruptcies();
        }

        public static SuitCaseNewPageWrapper WithANewSuit_click_Create_Case()
        {
            return OnHomePage()
                .Menu()
                .NewSuitCase()
                .AddSuit_click_Create_Case();
        }

        public class GetUserPermissionScalarQuery : IScalarQuery<User>
        {
            private readonly string _permissionFieldName;
            private readonly int _userId;

            // ReSharper disable once SuggestBaseTypeForParameter
            public GetUserPermissionScalarQuery(string permissionFieldName, User user)
            {
                var property = typeof(User).GetProperty(permissionFieldName);
                if (property is null)
                {
                    throw new ArgumentException("User doesn't have a field named '" + permissionFieldName + "'");
                }

                _permissionFieldName = permissionFieldName;
                _userId = user.Id;
            }

            public string SqlQuery => "select CAST(" + _permissionFieldName + " AS INT) from [user] where ID = " + _userId;
            public Func<User, bool> LinqQuery
            {
                get { return x => true; }
            }
        }
    }
}