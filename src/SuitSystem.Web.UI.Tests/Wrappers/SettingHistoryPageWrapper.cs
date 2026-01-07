using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SettingHistoryPageWrapper : IPageWrapper
	{
		public const string CommentText = "Test Setting Comment";
        public const string SettingHistoryTable = "tblHistory";
		private readonly IBrowserContext _browserContext;

		public SettingHistoryPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		private SettingHistoryPageWrapper Filter(bool settingEventsFilter, bool documentEventsFilter, bool commentEventsFilter, bool allEventsFilter)
		{
			this.UiState(
                x =>
                {
                    Controls.Filters.SettingEvents(x).CheckedState().SetValueTo(settingEventsFilter);
                    Controls.Filters.Documents(x).CheckedState().SetValueTo(documentEventsFilter);
                    Controls.Filters.Comments(x).CheckedState().SetValueTo(commentEventsFilter);
                    Controls.Filters.All(x).CheckedState().SetValueTo(allEventsFilter);
                },
                x => Controls.Filters.Filter(x).Click(timeOutMilliseconds: TimeSpan.FromSeconds(10).Milliseconds),
                x => x.WaitForPendingRequests(TimeSpan.FromSeconds(30).Milliseconds));
            return this;
		}

		public SettingHistoryPageWrapper FilterByAllEvents()
		{
			return Filter(false, false, false, true);
		}

		public SettingHistoryPageWrapper FilterByCommentsOnly()
		{
			return Filter(false, false, true, false);
		}

		public SettingHistoryPageWrapper FilterByDocuments()
		{
			return Filter(false, true, false, false);
		}

		public SettingHistoryPageWrapper FilterBySettingEvents()
		{
			return Filter(true, false, false, false);
		}

		public SettingHistoryPageWrapper ListAllEvents()
		{
			this.UiState(x =>
			{
                var history = x.TableWithId(SettingHistoryTable).Rows().ToList();
				history.Count.ShouldBeEqualTo(4);
			});
			return this;
		}

		public SettingHistoryPageWrapper ListEvents(int eventsCount, Action filterAction)
		{
			return ListEvents(eventsCount, new List<string>(), filterAction);
		}

		public SettingHistoryPageWrapper ListEvents(int eventsCount, IEnumerable<string> events, Action filterAction)
		{
			this.UiState(x =>
			{
                List<TableRowWrapper> history = null;
                x.WaitUntil(y =>
                {
	                filterAction();
					history = x.TableWithId(SettingHistoryTable).Rows().Where(z => z.Element.Text?.Trim().Length > 0).ToList();
	                return history.Count == eventsCount;
                }, errorMessage: "wait for " + eventsCount + " events", secondsToWait: 30);

				foreach (var event2 in events)
				{
					var @event = event2;
					history.Any(c => c.CellValues().Any(y => y.Contains(@event))).ShouldBeTrue();
				}
			});
			return this;
		}

		public SettingHistoryPageWrapper RollDownEvents(int beforeCount, int afterCount)
		{
			this.UiState(
				x => x.WaitUntil(y => x.GetWebElementsWithClassName("roll-down").Any(), errorMessage: "wait for roll-down element to exist")
					.SpansWithClassName("roll-down").First().ClickAndWaitForAngular()
				);
			this.UiState(
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-up").First().Displayed, errorMessage: "Wait for roll-up element to be displayed"),
                x => x.TableWithId(SettingHistoryTable).Rows().Count(y => y.Element.Text?.Trim().Length > 0).ShouldBeEqualTo(afterCount)
				);
			this.UiState(
				x => x.SpansWithClassName("roll-up").First().ClickAndWaitForAngular()
				);
			this.UiState(
				x => x.WaitUntil(y => y.GetWebElementsWithClassName("roll-down").First().Displayed, errorMessage: "wait for roll-down element to be displayed"),
                x => x.TableWithId(SettingHistoryTable).Rows().Count(y => y.Element.Text?.Trim().Length > 0).ShouldBeEqualTo(beforeCount)
				);
			return this;
		}

		public SettingHistoryPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular("Comment was successfully saved.");
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public SettingHistoryPageWrapper ChangeFirstCommentTo(string commentText)
		{
			new HistoryPageCommentModalWrapper(this).ChangeFirstCommentTo(commentText);
			return this;
		}

		public SettingHistoryPageWrapper DeleteFirstComment()
		{
			new HistoryPageCommentModalWrapper(this).DeleteFirstComment();
			return this;
		}
        public class Controls
        {
            public static class Filters
            {
                public static CheckBoxWrapper SettingEvents(IBrowserContext x)
                {
                    return x.CheckBoxWithId("settingevents");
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
            public static AngularNavigationControlWrapper SettingSummary(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkSettingSummary"));
            }
            public static AngularNavigationControlWrapper SelectDocuments(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Select Documents"));
            }
        }

    }
}