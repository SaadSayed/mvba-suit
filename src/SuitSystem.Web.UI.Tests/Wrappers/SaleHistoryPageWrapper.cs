using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SaleHistoryPageWrapper : IPageWrapper
	{
		public const string CommentText = "Test Sale Comment";
        public const string SaleHistoryTable = "tblHistory";
		private readonly IBrowserContext _browserContext;

		public SaleHistoryPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		private SaleHistoryPageWrapper Filter(bool saleEventsFilter, bool documentEventsFilter, bool commentEventsFilter, bool allEventsFilter)
		{
			this.UiState(
                x =>
                {
                    Controls.Filters.SaleEvents(x).CheckedState().SetValueTo(saleEventsFilter);
                    Controls.Filters.Documents(x).CheckedState().SetValueTo(documentEventsFilter);
                    Controls.Filters.Comments(x).CheckedState().SetValueTo(commentEventsFilter);
                    Controls.Filters.All(x).CheckedState().SetValueTo(allEventsFilter);
                },
                x => Controls.Filters.Filter(x).Click(timeOutMilliseconds: TimeSpan.FromSeconds(10).Milliseconds),
                x => x.WaitForPendingRequests(TimeSpan.FromSeconds(30).Milliseconds));
            return this;
		}

		public SaleHistoryPageWrapper FilterByAllEvents()
		{
			return Filter(false, false, false, true);
		}

		public SaleHistoryPageWrapper FilterByCommentsOnly()
		{
			return Filter(false, false, true, false);
		}

		public SaleHistoryPageWrapper FilterByDocuments()
		{
			return Filter(false, true, false, false);
		}

		public SaleHistoryPageWrapper FilterBySaleEvents()
		{
			return Filter(true, false, false, false);
		}

		public SaleHistoryPageWrapper ListAllEvents()
		{
			this.UiState("verify sale history row count", 
				x =>
			{
				var history = x.TableWithId(SaleHistoryTable).Rows().ToList();
				history.Count.ShouldBeEqualTo(4);
			});
			return this;
		}

		public SaleHistoryPageWrapper ListEvents(int eventsCount, Action filterAction)
		{
			return ListEvents(eventsCount, new List<string>(), filterAction);
		}

		public SaleHistoryPageWrapper ListEvents(int eventsCount, IEnumerable<string> events, Action filterAction)
		{
			this.UiState("verify history row count and contents",
				x =>
			{
				List<TableRowWrapper> history = null;
				x.WaitUntil(y =>
				{
					filterAction();
					history = x.TableWithId(SaleHistoryTable).Rows().Where(z => z.Element.Text?.Trim().Length > 0).ToList();
					return history.Count == eventsCount;
				}, errorMessage: "wait for " + eventsCount + " events", secondsToWait:30);

				foreach (var event2 in events)
				{
					var @event = event2;
					history.Any(c => c.CellValues().Any(y => y.Contains(@event))).ShouldBeTrue("expected event "+@event+" is not in the list.");
				}
			});
			return this;
		}

		public SaleHistoryPageWrapper RollDownEvents(int beforeCount, int afterCount)
		{
			this.UiState("roll down events",
				x => x.WaitUntil(y => x.GetWebElementsWithClassName("roll-down").Any(), errorMessage: "Wait for roll-down element to exist")
					.SpansWithClassName("roll-down").First().ClickAndWaitForAngular()
				);
			this.UiState("verify history row count after roll down",
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-up").First().Displayed, errorMessage: "wait for roll-up element to be displayed"),
				x => x.TableWithId(SaleHistoryTable).Rows().Count(y => y.Element.Text?.Trim().Length > 0).ShouldBeEqualTo(afterCount)
				);
			this.UiState("roll up events",
				x => x.SpansWithClassName("roll-up").First().ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide()
				);
			this.UiState("verify history row count after roll up",
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-down").First().Displayed, errorMessage: "Wait for roll-down element to be displayed"),
				x => x.TableWithId(SaleHistoryTable).Rows().Count(y => y.Element.Text?.Trim().Length > 0).ShouldBeEqualTo(beforeCount)
				);
			return this;
		}

		public SaleHistoryPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular("Comment was successfully saved.");
			return this;
		}

		public SaleHistoryPageWrapper ChangeFirstCommentTo(string commentText)
		{
			new HistoryPageCommentModalWrapper(this).ChangeFirstCommentTo(commentText);
			return this;
		}

		public SaleHistoryPageWrapper DeleteFirstComment()
		{
			new HistoryPageCommentModalWrapper(this).DeleteFirstComment();
			return this;
		}

		public SaleHistoryPageWrapper AddAHistoryComment(string comment)
		{
			this.UiState(
				"add a history comment",
				x => x.NavigationControlWithId("lnkAddComment").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue),
				x => x.InputWithId("comment").SetTo(comment))
				.Save();
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}
        public class Controls
        {
            public static class Filters
            {
                public static CheckBoxWrapper SaleEvents(IBrowserContext x)
                {
                    return x.CheckBoxWithId("saleevents");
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