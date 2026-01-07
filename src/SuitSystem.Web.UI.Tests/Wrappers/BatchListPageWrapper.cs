using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BatchListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public BatchListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BatchEditPageWrapper AddNewBatch(string batchName = null)
		{
			if (batchName is null)
			{
				batchName = Guid.NewGuid().ToString().Substring(0, 29);
			}

			this.UiState(
				x => x.RefreshPage(),
				x => x.WaitForPendingRequests(1000),
				x => Controls.NewButton(x).Click(),
				x => x.WaitUntil(y => y.DivWithId("addBatchModal").IsVisible().IsTrue, 1)
				);
			this.UiState(
				x => Controls.Name(x).SetTo(batchName),
				x => Controls.CreateButton(x).Click(),
				x => x.get_success_message_angular(CreateBatchAngular.Message_BatchWasSuccessfullyCreated),
				x => x.NavigationControlWithText(batchName).ClickAndWaitForAngular(),
				x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(500)),
				x => x.is_on_page_with_title("Edit Batch")
				);
			return new BatchEditPageWrapper(this);
		}

		public BatchEditPageWrapper EditBatch(string batch)
		{
			this.UiState(x => x.WaitUntil(y => y.LinkWithText(batch).IsVisible().IsTrue),
				x => x.LinkWithText(batch).ClickAndWaitForAngular());
			return new BatchEditPageWrapper(this);
		}

		public static class Controls
		{
			[Pure]
			public static AngularNavigationControlWrapper AssignButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btnAssignBatchesTo"));
			}

			[Pure]
			public static AngularNavigationControlWrapper CreateButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithText("Create"));
			}

			[Pure]
			public static AngularNavigationControlWrapper DeleteBatchesButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("deleteBatches"));
			}

			[Pure]
			public static TextBoxAndLabelWrapper Name(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Name:");
			}

			[Pure]
			public static AngularNavigationControlWrapper NewButton(IBrowserContext browserContext)
			{
				browserContext.WaitForPendingRequests(5000);
				var buttonsWithId = new List<ButtonWrapper>();
				browserContext.WaitUntil(y =>
				{
					if (buttonsWithId.Count == 1)
						return true;
					var buttons = y.Buttons()
						.Where(x => !string.IsNullOrEmpty(x.Id))
						.ToList();
					var buttonType = buttons.Where(x => x.Element.TagName.Equals("button", StringComparison.CurrentCultureIgnoreCase)).ToList();
					buttonsWithId = buttonType.Where(x => x.Id == "btnAddNewBatchFromBatchListPage").ToList();
					return buttonsWithId.Count == 1;
				});
				return new AngularNavigationControlWrapper(buttonsWithId.Single());
			}

			public static class AssignPopup
			{
				[Pure]
				// ReSharper disable once MemberHidesStaticFromOuterClass
				public static AngularNavigationControlWrapper AssignButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnAssign"));
				}

				[Pure]
				public static DropDownListAndLabelWrapper AssignTo(IBrowserContext x)
				{
					return new DropDownListAndLabelWrapper(x, "Assign Batch To:");
				}

				[Pure]
				public static TextBoxAndLabelWrapper Comment(IBrowserContext x)
				{
					return new TextBoxAndLabelWrapper(x, "Comment:");
				}
			}
		}
	}
}