using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitCaseHistoryPageWrapper : SuitCaseRelatedPageBase
	{
		public const string CommentText = "Test Case Comment";
        public const string CaseHistoryTable = "tblHistory";
		private readonly IBrowserContext _browserContext;

		public SuitCaseHistoryPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public SuitCaseHistoryPageWrapper ChangeFirstCommentTo(string commentText)
		{
			new HistoryPageCommentModalWrapper(this).ChangeFirstCommentTo(commentText);
			return this;
		}

		public SuitCaseHistoryPageWrapper DeleteFirstComment()
		{
			new HistoryPageCommentModalWrapper(this).DeleteFirstComment();
			return this;
		}

		private SuitCaseHistoryPageWrapper Filter(bool caseEventsFilter, bool documentEventsFilter, bool commentEventsFilter, bool allEventsFilter)
		{
		    this.UiState(
				x =>
				{
					Controls.Filters.CaseEvents(x).CheckedState().SetValueTo(caseEventsFilter);
					Controls.Filters.Documents(x).CheckedState().SetValueTo(documentEventsFilter);
					Controls.Filters.Comments(x).CheckedState().SetValueTo(commentEventsFilter);
					Controls.Filters.All(x).CheckedState().SetValueTo(allEventsFilter);
				},
				x => Controls.Filters.Filter(x).Click(timeOutMilliseconds: TimeSpan.FromSeconds(10).Milliseconds),
				x => x.WaitForPendingRequests(TimeSpan.FromSeconds(30).Milliseconds));
			return this;
		}

		public SuitCaseHistoryPageWrapper FilterByAllEvents()
		{
			return Filter(false, false, false, true);
		}

		public SuitCaseHistoryPageWrapper FilterByCaseEvents()
		{
			return Filter(true, false, false, false);
		}

		public SuitCaseHistoryPageWrapper FilterByCommentsOnly()
		{
			return Filter(false, false, true, false);
		}

		public SuitCaseHistoryPageWrapper FilterByDocuments()
		{
			return Filter(false, true, false, false);
		}

		public SuitCaseHistoryPageWrapper ListEvents(int eventsCount, Action filterAction)
		{
			return ListEvents(eventsCount, new List<string>(), filterAction);
		}

		public SuitCaseHistoryPageWrapper ListEvents(int eventsCount, IEnumerable<string> events, Action filterAction)
		{
			this.UiState("ListEvents", x =>
			{
				List<TableRowWrapper> history = null;
				x.WaitUntil(y =>
				{
					filterAction();
					history = y.TableWithId(CaseHistoryTable).Rows().ToList();
					return history.Count == eventsCount;
				}, () => "wait for " + eventsCount + " events, found "+history?.Count, secondsToWait: 30);

				foreach (var @event in events)
				{
					var event2 = @event;
					history.Any(c => c.CellValues().Any(y => y.Contains(event2))).ShouldBeTrue();
				}
			});
			return this;
		}

		public SuitCaseHistoryPageWrapper RollDownEvents(int beforeCount, int afterCount)
		{
			this.UiState(
				x => x.WaitUntil(y => x.GetWebElementsWithClassName("roll-down").Any(), errorMessage:"wait for roll-down element to exist")
					.SpansWithClassName("roll-down").First().ClickAndWaitForAngular()
				);
			this.UiState(
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-up").First().Displayed, errorMessage:"wait for roll-up element to display"),
                x => x.TableWithId(CaseHistoryTable).Rows().Count().ShouldBeEqualTo(afterCount)
				);
			this.UiState(
				x => x.SpansWithClassName("roll-up").First().ClickAndWaitForAngular()
				);
			this.UiState(
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-down").First().Displayed, errorMessage:"wait for roll-down element to display"),
                x => x.TableWithId(CaseHistoryTable).Rows().Count().ShouldBeEqualTo(beforeCount)
				);
			return this;
		}

		public SuitCaseHistoryPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular("Comment was successfully saved.");
			return this;
        }

        public SuitCaseHistoryPageWrapper AddComment(string commentText)
        {

            this.UiState(
                    x => Controls.AddComment(x).Click(),
                    x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue),
                    x => x.InputWithId("comment").SetTo(commentText))
                .Save()
                .UiState(x => x.WaitForSpinnerToHide())
                ;
            return this;
        }

        public class Controls
        {
            public static AngularNavigationControlWrapper AddComment(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkAddComment"));
            }
            public static class Filters
            {
                public static CheckBoxWrapper CaseEvents(IBrowserContext x)
                {
                    return x.CheckBoxWithId("caseevents");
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