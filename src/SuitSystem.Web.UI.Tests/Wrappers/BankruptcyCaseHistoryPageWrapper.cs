using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyCaseHistoryPageWrapper : IPageWrapper
	{
		public const string CommentText = "Test Bankruptcy Comment";
        public const string CaseHistoryTable = "tblHistory";
		private readonly IBrowserContext _browserContext;

		public BankruptcyCaseHistoryPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		private BankruptcyCaseHistoryPageWrapper Filter(bool caseEventsFilter, bool documentEventsFilter, bool commentEventsFilter, bool allEventsFilter)
		{
			this.UiState(
                x =>
                {
                    Controls.Filters.BankruptcyCaseEvents(x).CheckedState().SetValueTo(caseEventsFilter);
                    Controls.Filters.Documents(x).CheckedState().SetValueTo(documentEventsFilter);
                    Controls.Filters.Comments(x).CheckedState().SetValueTo(commentEventsFilter);
                    Controls.Filters.All(x).CheckedState().SetValueTo(allEventsFilter);
                },
                x => Controls.Filters.Filter(x).Click(timeOutMilliseconds: TimeSpan.FromSeconds(10).Milliseconds),
                x => x.WaitForPendingRequests(TimeSpan.FromSeconds(30).Milliseconds));
            return this;
		}

		public BankruptcyCaseHistoryPageWrapper FilterByAllEvents()
		{
			return Filter(false, false, false, true);
		}

		public BankruptcyCaseHistoryPageWrapper FilterByBankruptcyCaseEvents()
		{
			return Filter(true, false, false, false);
		}

		public BankruptcyCaseHistoryPageWrapper FilterByCommentsOnly()
		{
			return Filter(false, false, true, false);
		}

		public BankruptcyCaseHistoryPageWrapper FilterByDocuments()
		{
			return Filter(false, true, false, false);
		}

		public BankruptcyCaseHistoryPageWrapper ListEvents(int eventsCount, Action filterAction)
		{
			return ListEvents(eventsCount, new List<string>(), filterAction);
		}

		public BankruptcyCaseHistoryPageWrapper ListEvents(int eventsCount, IEnumerable<string> events, Action filterAction)
		{
			List<TableRowWrapper> history = null;
            this.UiState(x => 
				x.WaitUntil(y =>
				{
					filterAction();
					history = y.TableWithId(CaseHistoryTable).Rows().Where(z => z.Element.Text?.Trim().Length > 0).ToList();
					return history.Count == eventsCount;
				}, errorMessage: "wait for "+eventsCount+" events", secondsToWait:30));

			foreach (var @event in events)
			{
				history.Any(c => c.CellValues().Any(x => x.Contains(@event))).ShouldBeTrue("expected event " + @event + " is not in the list.");
			}
			return this;
		}

		public BankruptcyCaseHistoryPageWrapper RollDownEvents(int beforeCount, int afterCount)
		{
			this.UiState(
				x => x.WaitUntil(y => x.GetWebElementsWithClassName("roll-down").Any(), errorMessage: "wait for roll-down element to exist")
					.SpansWithClassName("roll-down").First().ClickAndWaitForAngular()
				);
			this.UiState(
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-up").First().Displayed, errorMessage: "wait for roll-up element to be displayed"),
                x => x.TableWithId(CaseHistoryTable).Rows().Count(y => y.Element.Text?.Trim().Length > 0).ShouldBeEqualTo(afterCount)
				);
			this.UiState(
				x => x.SpansWithClassName("roll-up").First().ClickAndWaitForAngular()
				);
			this.UiState(
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-down").First().Displayed, errorMessage: "wait for roll-down element to be displayed"),
                x => x.TableWithId(CaseHistoryTable).Rows().Count(y => y.Element.Text?.Trim().Length > 0).ShouldBeEqualTo(beforeCount)
				);
			return this;
		}

		public BankruptcyCaseHistoryPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular("Comment was successfully saved.");
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public BankruptcyCaseHistoryPageWrapper ChangeFirstCommentTo(string commentText)
		{
			new HistoryPageCommentModalWrapper(this).ChangeFirstCommentTo(commentText);
			return this;
		}

		public BankruptcyCaseHistoryPageWrapper DeleteFirstComment()
		{
			new HistoryPageCommentModalWrapper(this).DeleteFirstComment();
			return this;
        }
        public class Controls
        {
            public static class Filters
            {
                public static CheckBoxWrapper BankruptcyCaseEvents(IBrowserContext x)
                {
                    return x.CheckBoxWithId("bankruptcycaseevents");
                }

                public static CheckBoxWrapper Documents(IBrowserContext x)
                {
                    return x.CheckBoxWithId("documents");
                }

                public static CheckBoxWrapper Comments(IBrowserContext x)
                {
                    return x.CheckBoxWithId("comments");
                }
                public static CheckBoxWrapper All(IBrowserContext x)
                {
                    return x.CheckBoxWithId("all");
                }
                public static AngularNavigationControlWrapper Filter(IBrowserContext x)
                {
                    return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnFilterEvents"));
                }
            }
        }

    }
}