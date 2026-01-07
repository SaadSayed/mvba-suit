using System;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitCaseEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SuitCaseEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BatchListPageWrapper NavigateToBatches()
		{
			this.UiState(x => x.LinkWithId("lnkAccounts").ClickAndWaitForAngular(),
				x => x.LinkWithId("lnkBatches").ClickAndWaitForAngular());
			return new BatchListPageWrapper(this);
		}

		public SuitCaseDetailPageWrapper ReturnToCaseDetail()
		{
			this.UiState(x => x.NavigationControlWithId("btnReturnToCase").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide(60));
			return new SuitCaseDetailPageWrapper(this);
		}

		public SuitCaseDetailPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<Case>();
			return new SuitCaseDetailPageWrapper(this);
		}

		public SuitCaseEditPageWrapper SetCauseNumber(string causeNumber)
		{
			this.UiState(
				x => x.InputWithLabel("Cause Number:").SetTo(causeNumber)
				);
			return this;
		}

		public SuitCaseEditPageWrapper SetCounty(string countyName)
		{
			this.UiState(
				x => x.InputWithLabel("County:").SetTo(countyName)
				);
			return this;
		}

		public SuitCaseEditPageWrapper SetCourtNumber(string courtNumber)
		{
			this.UiState(
				x => x.WaitUntil(y => y.DropDownListWithLabel("Court Number:").HasOption(courtNumber)),
				x => x.InputWithLabel("Court Number:").SetTo(courtNumber)
				);
			return this;
		}

		public SuitCaseEditPageWrapper SetCourtType(CourtType courtType)
		{
			this.UiState(
				x => x.InputWithLabel("Court Type:").SetTo(courtType.Description)
				);
			return this;
		}

		public SuitCaseEditPageWrapper SetDateFiled(string dateFiled)
		{
			this.UiState(
				x => x.InputWithLabel("Date Filed:").SetTo(dateFiled)
				);
			return this;
		}

		public SuitCaseEditPageWrapper SetJudgmentDate(DateTime judgmentDate)
		{
			this.UiState("set judgment date to " + judgmentDate,
				x => x.InputWithLabel("Judgment Date:").SetTo(judgmentDate.ToShortDateString())
				);
			return this;
		}

		public SuitCaseEditPageWrapper SetJudgmentType(JudgmentType judgmentType)
		{
			this.UiState("set judgment type to " + judgmentType.Description,
				x => x.InputWithLabel("Judgment Type:").SetTo(judgmentType.Description)
				);
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Save"));
            }
            public static AngularNavigationControlWrapper CancelInput(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnCancelInput"));
            }
            public static AngularNavigationControlWrapper ConfirmInput(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnConfirmInput"));
            }
        }
	}
}