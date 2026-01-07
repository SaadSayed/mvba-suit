using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using JetBrains.Annotations;

using SuitSystem.Web.UI.Tests.Pages.Suit.FileUpload;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class FileUploadPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public FileUploadPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public FileUploadPageWrapper CheckForError(bool hasError, string errorMessage = "")
		{
			IEnumerable<RemoteWebElementWrapper> errors = null;
			this.UiState(x => errors = x.GetWebElementsWithClassName("error_label"));
			if (errors is null)
			{
				hasError.ShouldBeEqualTo(false, "No Errors were detected. Should have thrown error: " + errorMessage);
				return this;
			}
			if (!errors.Any(x => x.Text.Contains(errorMessage)))
			{
				hasError.ShouldBeEqualTo(false, "Should have thrown error: " + errorMessage);
				return this;
			}
			this.UiState(x =>
			{
				if (x.ButtonWithId("btnStartUpload").Exists().IsTrue)
				{
					x.ButtonWithId("btnStartUpload").IsEnabled().ShouldBeFalse();
				}
			});
			return this;
		}

		public FileUploadPageWrapper DeleteFile()
		{
			this.UiState(
				x => x.WaitForSpinnerToHide(),
				x => x.CheckBoxesWithName("files").First().CheckIt(),
				x => Controls.Delete(x).Click(),
				x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes(),
				x => x.WaitForSpinnerToHide(),
				x => x.get_success_message_angular($"{FileUploadTests2.NewFileName} was successfully deleted")
			);
			MessageQueueHelper.WaitForQueueToEmpty(this);
			return this;
		}

		public FileUploadPageWrapper Start()
		{
			this.UiState(x => Controls.Save(x).Click());
			return this;
		}

		public FileUploadPageWrapper SelectFile(string path)
		{
			this.UiState(x => x.InputWithId("file").SetTo(path),
				x => x.WaitUntil(y => y.InputWithId("fileDescription").IsVisible().IsTrue, errorMessage:"wait for file upload description to show"));
			return this;
		}

		public FileUploadPageWrapper WaitForUploadToFinish()
		{
			this.UiState(x => x.WaitUntil(y => y.CheckBoxesWithName("files").Any(), errorMessage:"wait for file upload description to exist"));
			return this;
		}

		public static class Controls
		{
			[Pure]
			public static CheckBoxWrapper FileStamped(IBrowserContext x)
			{
				return x.CheckBoxWithLabel("File-Stamped:");
			}
			[Pure]
			public static IAmGenericInputThatCanBeChanged FileDescription(IBrowserContext x)
			{
				return x.InputWithLabel("File Description (75 chars):");
			}

            public static AngularNavigationControlWrapper Delete(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnDelete"));
            }
            public static AngularNavigationControlWrapper New(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("New"));
            }
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Save"));
            }
		}
	}
}