using System;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class AdvancedSearchPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AdvancedSearchPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public AdvancedSearchPageWrapper SelectCitation()
		{
			this.UiState(
				x => x.RadioOptionWithId("citationList").SelectIt()
				);
			return this;
		}
		
		public AdvancedSearchPageWrapper CheckIntervention()
		{
			this.UiState(
				x =>
				{
					x.WaitForSpinnerToHide();
					x.CheckBoxWithId("intervention").CheckIt();
				});
			return this;
		}

		public AdvancedSearchPageWrapper CheckTaxWarrant()
		{
			this.UiState(
				x =>
				{
					x.WaitForSpinnerToHide();
					x.CheckBoxWithId("taxwarrant").CheckIt();
				});
			return this;
		}
		
		public AdvancedSearchPageWrapper UnCheckSuit()
		{
			this.UiState(
				x =>
				{
					x.WaitForSpinnerToHide();
					x.CheckBoxWithId("suit").ClickAndWaitForAngular();
				});
			return this;
		}

		public AdvancedSearchPageWrapper Search()
		{
			this.UiState(x => Controls.Search(x).Click());
			this.UiState(x => x.WaitUntil(y => y.SpanWithId("searchResultsMessage").Exists().IsTrue, TimeSpan.FromSeconds(30).Milliseconds));
			return this;
		}

		public AdvancedSearchPageWrapper Download()
		{
			this.UiState(
				x => Controls.Download(x).Click()
				);
			return this;
		}

		public AdvancedSearchPageWrapper SelectJurisdictions(params string[] jurisdictions)
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			foreach (var jurisdictionName in jurisdictions)
			{
				var name = jurisdictionName;
				this.UiState(
					x => x.MultiSelectWithLabel("Plaintiff/Intervenor Jurisdictions:").Select(name)
					);
			}
			return this;
		}

		public AdvancedSearchPageWrapper SelectCounties(params string[] counties)
		{
			foreach (var county in counties)
			{
				var name = county;
				this.UiState(
					x => x.MultiSelectWithLabel("Filing Counties:").Select(name)
					);
			}
			return this;
		}

		public AdvancedSearchPageWrapper SelectCaseStatus(params string[] status)
		{
			foreach (var caseStatus in status)
			{
				var name = caseStatus;
				this.UiState(
					x => x.MultiSelectWithLabel("Case Status:").Select(name)
					);
			}
			return this;
		}

		public AdvancedSearchPageWrapper SelectCourts(params string[] courts)
		{
			foreach (var court in courts)
			{
				var name = court;
				this.UiState(
					x => x.MultiSelectWithLabel("Courts:").Select(name)
					);
			}
			return this;
		}

		public AdvancedSearchPageWrapper SelectJudgment(string judgmentType)
		{
			this.UiState(
					x => x.CheckBoxWithId(judgmentType).CheckIt()
			);
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper Search(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSearch"));
            }
            public static AngularNavigationControlWrapper Download(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnDownload"));
            }
        }
	}
}