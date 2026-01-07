using System;
using System.Collections.Generic;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class AnswerEditPageWrapper : SuitCaseRelatedPageBase
	{
        public readonly IBrowserContext BrowserContext;
		public AnswerEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public AnswerNewPageWrapper AddNew()
		{
			this.UiState(x => Controls.New(x).Click());
			return new AnswerNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitDefendantEditPageWrapper Cancel_ReturnToDefendantEditPage()
		{
			this.UiState(
				x => x.WaitForSpinnerToHide(),
				x => Controls.Defendant(x).Click(),
				x => new YesNoModalWrapper(this, "unSavedChanges").ClickYes(), // are you sure
				x => x.is_on_Edit_page<Defendant>()
				);
			return new SuitDefendantEditPageWrapper(SuitCaseDetailPageWrapper, this);
        }
        public SuitDefendantEditPageWrapper Go_to_defendant(string defendantNameInLink)
        {
            this.UiState(
                x => x.LinkWithText(defendantNameInLink).ClickAndWaitForAngular()
            );

            return new SuitDefendantEditPageWrapper(this);
        }

        public AnswerEditPageWrapper ClearServiceContact()
		{
			this.UiState(x => Controls.ClearServiceContactName(x).Click());
			return this;
		}

		public AnswerEditPageWrapper Save()
		{
			new ClickSaveWrapper(BrowserContext).SaveByLabelGetSuccessMessageAngular<Answer>();
			return new AnswerEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public AttorneyLookupModalWrapper SearchImpact()
		{
			this.UiState(
				x => Controls.SearchAttorneys(x).Click(),
				x => Controls.SearchModal(x).ShouldBeVisible(),
				x => x.WaitUntil(y => y.RadioOptionWithId("attorney_0").Exists().IsTrue, errorMessage:"wait for search results to exist"));
			return new AttorneyLookupModalWrapper(SuitCaseDetailPageWrapper, this);
		}

		public AnswerEditPageWrapper Select_defendants(params int[] indexesIntCheckBoxArray)
		{
			this.UiState(x =>
			{
				var checkBoxesWithName = Controls.DefendantCheckBoxes(x);
				for (var i = 0; i < checkBoxesWithName.Count; i++)
				{
					if (indexesIntCheckBoxArray.Contains(i))
					{
						checkBoxesWithName[i].CheckIt();
					}
				}
			});
			return this;
		}

		public AttorneyLookupModalWrapper SearchServiceContacts()
		{
			this.UiState(
				x => Controls.ServiceContactNameSearch(x).Click(),
                x=> x.WaitForPendingRequests(TimeSpan.FromSeconds(1).Milliseconds),
				x => x.WaitUntil(y => Controls.ServiceContactModal(y).IsVisible().IsTrue, errorMessage: "wait for search service contacts dialog"),
				x => x.WaitUntil(y => y.RadioOptionWithId("serviceContactSearchResultId_0").Exists().IsTrue, errorMessage: "wait for radio option to exist"),
				x => x.WaitUntil(y => y.RadioOptionWithId("serviceContactSearchResultId_0").IsVisible().IsTrue, errorMessage: "wait for radio option to be visible"),
				x => x.WaitUntil(y => y.RadioOptionWithId("serviceContactSearchResultId_0").IsEnabled().IsTrue, errorMessage: "wait for radio option to be enabled"));
			return new AttorneyLookupModalWrapper(SuitCaseDetailPageWrapper, this);
		}

        public static class Controls
        {
            public static AngularNavigationControlWrapper New(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText(" New"));
            }
            public static AngularNavigationControlWrapper Defendant(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Defendant"));
            }
            public static AngularNavigationControlWrapper ClearServiceContactName(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnk_clearServiceContactName"));
            }
            public static AngularNavigationControlWrapper SearchAttorneys(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkSearchAttorneys"));
            }
            public static DivWrapper SearchModal(IBrowserContext x)
            {
                return x.DivWithId("attorneySearchModal");
            }
            public static IReadOnlyList<CheckBoxWrapper> DefendantCheckBoxes(IBrowserContext x)
            {
                return x.CheckBoxesWithName("defendants").ToList();
            }
            public static AngularNavigationControlWrapper ServiceContactNameSearch(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnServiceContactNameSearch"));
            }
            public static DivWrapper ServiceContactModal(IBrowserContext x)
            {
                return x.DivWithId("addEFileTexasServiceContactGuidModal2");
            }

            public static IAmGenericInputThatCanBeChanged Name(IBrowserContext x)
            {
                return x.InputWithLabel("Name:");
            }
            public static IAmGenericInputThatCanBeChanged BarNumber(IBrowserContext x)
            {
                return x.InputWithLabel("Bar Number:");
            }
            public static IAmGenericInputThatCanBeChanged FirmName(IBrowserContext x)
            {
                return x.InputWithLabel("Firm Name:");
            }
            public static IAmGenericInputThatCanBeChanged CareOf(IBrowserContext x)
            {
                return AddressWrapper.Controls.Generic.CareOf(x);
            }
            public static IAmGenericInputThatCanBeChanged Street(IBrowserContext x)
            {
                return AddressWrapper.Controls.Generic.Street(x);
            }
            public static IAmGenericInputThatCanBeChanged City(IBrowserContext x)
            {
                return AddressWrapper.Controls.Generic.City(x);
            }
            public static DropDownListAndLabelWrapper State(IBrowserContext x)
            {
                return AddressWrapper.Controls.Generic.State(x);
            }
            public static IAmGenericInputThatCanBeChanged ZipCode(IBrowserContext x)
            {
                return AddressWrapper.Controls.Generic.ZipCode(x);
            }
            public static IAmGenericInputThatCanBeChanged ZipPlus(IBrowserContext x)
            {
                return AddressWrapper.Controls.AttorneyPrefix.ZipPlus(x);
            }
            public static IAmGenericInputThatCanBeChanged Phone(IBrowserContext x)
            {
                return x.InputWithLabel("Phone:");
            }
            public static IAmGenericInputThatCanBeChanged PhoneExtension(IBrowserContext x)
            {
                return x.InputWithId("attorney_phone_extension");
            }
            public static IAmGenericInputThatCanBeChanged Fax(IBrowserContext x)
            {
                return x.InputWithLabel("Fax:");
            }
            public static IAmGenericInputThatCanBeChanged FaxExtension(IBrowserContext x)
            {
                return x.InputWithId("attorney_fax_extension");
            }
            public static IAmGenericInputThatCanBeChanged Email(IBrowserContext x)
            {
                return x.InputWithLabel("Email:");
            }

            public static string Id(IBrowserContext x)
            {
                return x.GetHiddenDataValueWithId("id");
            }
        }
	}
}