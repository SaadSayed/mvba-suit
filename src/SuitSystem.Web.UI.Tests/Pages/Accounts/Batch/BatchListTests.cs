using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.Batch
{
	[UsedImplicitly]
	public class BatchListTests
    {
        [TestFixture]
        public class Batch_navigation : BrowserTestBase
        {
            [Test][Retry(2)]
            public void Should_be_able_to_navigate_to_the_Batches_page()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .UiState("check page title",
                        x => x.is_on_page_with_title("Batches")
                    );
            }
        }

        [TestFixture]
		public class When_a_batch_is_selected : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_show_the__Assign__drop_down_list()
			{
				Start
					.OnHomePage()
					.Menu()
					.Batches()
					.AddNewBatch()
					.ReturnToBatches()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							var checkBox = x.CheckBoxesWithName("batchIds").First();
                            checkBox?.ClickAndWaitForAngular();
                        },
						x => BatchListPageWrapper.Controls.DeleteBatchesButton(x).IsVisible().ShouldBeTrue(),
						x => BatchListPageWrapper.Controls.AssignButton(x).IsVisible().ShouldBeTrue()
					);
			}
		}

		[TestFixture]
		public class When_Assign_is_clicked : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_be_able_to_assign_the_batch_to_someone()
			{
				var hcUser = ChatUser.GetFor(Environment.UserName);
				var displayName = hcUser is null ? "Aeridy Williams" 
					: IoCUtility.GetInstance<IMediator>().Send(new TryGetUserByLoginNameResolveAlias.Request(Environment.UserName)).Result.DisplayName;
				Start
					.OnHomePage()
					.Menu()
					.Batches()
					.AddNewBatch()
					.ReturnToBatches()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							var checkBox = x.CheckBoxesWithName("batchIds").First();
                            checkBox?.ClickAndWaitForAngular();
                        })
					.UiState(
						x => BatchListPageWrapper.Controls.AssignButton(x).Click(),
						x => x.WaitUntil(y => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).IsVisible().IsTrue),
						x => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).SetTo(displayName),
						x => BatchListPageWrapper.Controls.AssignPopup.Comment(x).SetTo("test"),
						x => BatchListPageWrapper.Controls.AssignPopup.AssignButton(x).Click(),
						x => x.get_success_message_angular("Batch was assigned to " + displayName)
					);
			}

			[Test][Retry(2)]
			public void Should_show_populated_Assign_To_ddl_in_the_popup()
			{
				Start
					.OnHomePage()
					.Menu()
					.Batches()
					.AddNewBatch()
					.ReturnToBatches()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							var checkBox = x.CheckBoxesWithName("batchIds").First();
                            checkBox?.ClickAndWaitForAngular();
                        })
					.UiState(
						x => BatchListPageWrapper.Controls.AssignButton(x).Click(),
						x => x.WaitUntil(y => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).IsVisible().IsTrue),
						x => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).HasOption("Aeridy Williams").ShouldBeTrue()
					);
			}
		}

		[TestFixture]
		public class When_a_batch_with_same_name_has_already_been_assigned_to_the_user : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_be_able_to_handle_duplicate_batch_name_assignment()
			{
				const string displayName = "Aeridy Williams";
				const string batchName = "test";

				Start
					.OnHomePage()
					.Menu()
					.Batches()
					.AddNewBatch(batchName)
					.ReturnToBatches()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							var checkBox = x.CheckBoxesWithName("batchIds").First();
                            checkBox?.ClickAndWaitForAngular();
                        })
					.UiState(
						x => BatchListPageWrapper.Controls.AssignButton(x).Click(),
						x => x.WaitUntil(y => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).IsVisible().IsTrue),
						x => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).SetTo(displayName),
						x => BatchListPageWrapper.Controls.AssignPopup.Comment(x).SetTo("test"),
						x => BatchListPageWrapper.Controls.AssignPopup.AssignButton(x).Click(),
						x => x.WaitUntil(y=>y.Browser.Url.Contains("batches"), 30),
						x => x.get_success_message_angular("Batch was assigned to " + displayName)
					)
					.AddNewBatch(batchName)
					.ReturnToBatches()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							var checkBox = x.CheckBoxesWithName("batchIds").First();
                            checkBox?.ClickAndWaitForAngular();
                        })
					.UiState(
						x => BatchListPageWrapper.Controls.AssignButton(x).Click(),
						x => x.WaitUntil(y => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).IsVisible().IsTrue),
						x => BatchListPageWrapper.Controls.AssignPopup.AssignTo(x).SetTo(displayName),
						x => BatchListPageWrapper.Controls.AssignPopup.Comment(x).SetTo("test"),
						x => BatchListPageWrapper.Controls.AssignPopup.AssignButton(x).Click(),
						x => x.WaitUntil(y=>y.Browser.Url.Contains("batches"), 30),
						x => x.get_success_message_angular("Batch was assigned to " + displayName)
					);
			}
		}
    }
}