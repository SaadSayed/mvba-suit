using System;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class HistoryPageCommentModalWrapper : IPageWrapper
	{
		public HistoryPageCommentModalWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }

		public void ChangeFirstCommentTo(string commentText)
		{
			this.UiState("click edit comment icon", x => x.NavigationControlsWithClassName("editComment").First().ClickAndWaitForAngular());
			new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000));
			this.UiState(x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue));
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.InputWithId("comment").SetTo(""));
			new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000));
			this.UiState("change comment to: " + commentText, x => x.InputWithId("comment").SetTo(commentText));
			this.UiState(x => x.WaitUntil(y => y.InputWithId("comment").HasTextValue(commentText)));
		}

		public void DeleteFirstComment()
		{
			var commentId = "";

            this.UiState("deleting first comment",
                x =>
                {
	                var navigationControl = x.NavigationControlsWithClassName("deleteComment").First();
	                var id = navigationControl.Id;
	                if (!string.IsNullOrEmpty(id))
	                {
		                var parts = id.Split('_');
		                commentId = parts[1];
	                }
	                navigationControl.ClickAndWaitForAngular();
                },
				x => new YesNoModalWrapper(this, "deleteModal_" + commentId).ClickYes()
            );
			this.UiState(x => x.WaitForSpinnerToHide());
		}
	}
}