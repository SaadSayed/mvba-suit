using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CountyEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public CountyEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public string CaseCategoryCode { get; set; }
		public string CourtCode { get; set; }
		public string SuitCaseTypeCode { get; set; }
		public string TaxWarrantCaseTypeCode { get; set; }

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public StateCourtEditPageWrapper ConfigureCourts()
		{
			this.UiState(x => x.NavigationControlWithText("Configure Courts").ClickAndWaitForAngular());
			return new StateCourtEditPageWrapper(this);
		}

		public CountyEditPageWrapper EnableEfilingLink(bool enable)
		{
			this.UiState(x => x.CheckBoxWithId("eFilingLinkEnabled").CheckedState().SetValueTo(enable));
			return new CountyEditPageWrapper(this);
		}

		public CountyEditPageWrapper ScrollToCountyListLink()
		{
			this.UiState(x => x.LinkWithText("County List").ScrollToIt(-100));
			return new CountyEditPageWrapper(this);
		}

		public CountyListPageWrapper ReturnToCountyList()
		{
			this.UiState(x => x.LinkWithText("County List").ClickAndWaitForAngular());
			return new CountyListPageWrapper(this);
		}

		public HomePageWrapper ReturnToHomePage()
		{
			this.UiState(x => x.LinksWithClassName("navbar-brand").First().ClickAndWaitForAngular());
			return new HomePageWrapper(_browserContext);
		}

		public CountyEditPageWrapper SaveCaseConfiguration()
		{
			this.UiState(
				x => x.NavigationControlWithId("caseConfiguration_save").ScrollToIt(-100),
				x => x.NavigationControlWithId("caseConfiguration_save").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests(),
				x => x.is_on_Edit_page<County>());

			return new CountyEditPageWrapper(this);
		}

		public CountyEditPageWrapper SetUpDamageAmountTypes()
		{
			this.UiState(x => x.WaitUntil(y => y.DropDownListWithId(DamageAmountType.High.Key).HasOption(DamageAmountType.High.Description)));
			this.UiState(x => x.DropDownListWithId(DamageAmountType.Low.Key).Select(DamageAmountType.Low.Description));
			this.UiState(x => x.DropDownListWithId(DamageAmountType.Medium.Key).Select(DamageAmountType.Medium.Description));
			this.UiState(x => x.DropDownListWithId(DamageAmountType.High.Key).Select(DamageAmountType.High.Description));
			return this;
		}

		public CountyEditPageWrapper SetUpRemedyType()
		{
			this.UiState(x => x.WaitUntil(y => y.DropDownListWithId("remedyCode").HasOption("Attachment")));
			this.UiState(x => x.DropDownListWithId("remedyCode").SelectAnyOptionExcept("Select"));
			return this;
		}
	}
}