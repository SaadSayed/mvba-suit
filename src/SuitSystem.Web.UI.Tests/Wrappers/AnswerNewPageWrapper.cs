using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class AnswerNewPageWrapper : SuitCaseRelatedPageBase
	{
        public readonly IBrowserContext BrowserContext;

		public AnswerNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
            BrowserContext = pageWrapper.BrowserContext;
		}

		public AnswerNewPageWrapper ClearServiceContact()
		{
			this.UiState(x => Controls.ClearServiceContactName(x).Click());
			return this;
		}

		public AnswerNewPageWrapper Populate()
		{
			enter_an_answer_date();
			SetAnswerType(AnswerType.Disclaimer);
			select_a_defendant();
			return this;
		}

        public AnswerEditPageWrapper Save()
        {
            new ClickSaveWrapper(BrowserContext).SaveByLabelGetSuccessMessageAngular<Answer>();
            this.UiState(
                x => x.WaitForPendingRequests(TimeSpan.FromSeconds(1).Milliseconds) 
            );

            return new AnswerEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public AttorneyLookupModalWrapper SearchImpact()
		{
			this.UiState(
				x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5000)),
				x => Controls.SearchAttorneys(x).Click(),
				x => x.WaitForSpinnerToHide(),
				x => Controls.AttorneySearchModal(x).ShouldBeVisible(),
				x => x.WaitUntil(y => y.RadioOptionWithId("attorney_0").Exists().IsTrue, errorMessage:"wait for radio option to exist"));
			return new AttorneyLookupModalWrapper(SuitCaseDetailPageWrapper, this);
		}

		public AnswerNewPageWrapper Select_all_defendants()
		{
			this.UiState(x =>
			{
				var checkBoxesWithName = Controls.DefendantCheckBoxes(x);
				checkBoxesWithName.ForEach(y => y.CheckIt());
			});
			return this;
		}

		public AnswerNewPageWrapper Select_defendants(params int[] indexesIntCheckBoxArray)
		{
			this.UiState(
				x => x.WaitUntil(y=> Controls.DefendantCheckBoxes(y).Any()),
				x =>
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

		public AnswerNewPageWrapper SetAnswerType(AnswerType answerType)
		{
			return this.UiState(x => Controls.AnswerType(x).SetTo(answerType.Description));
		}

		public AnswerNewPageWrapper enter_an_answer_date()
		{
			return this.UiState(x => Controls.AnswerDate(x).SetTo("12/13/2010").Blur());
		}

		public AnswerNewPageWrapper select_a_defendant()
		{
			this.UiState(x => x.CheckBoxWithId("answerDefendantIds_0").CheckIt());
			return this;
		}

        public static class Controls
        {
            public static TextBoxWrapper eFileServiceContact(IBrowserContext x)
            {
                return x.TextBoxWithLabel("eFiling Service Contact:");
            }
            public static AngularNavigationControlWrapper ClearServiceContactName(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnk_clearServiceContactName"));
            }
            public static AngularNavigationControlWrapper SearchAttorneys(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("lnkSearchAttorneys"));
            }
            public static DivWrapper AttorneySearchModal(IBrowserContext x)
            {
                return x.DivWithId("attorneySearchModal");
            }
            public static IReadOnlyList<CheckBoxWrapper> DefendantCheckBoxes(IBrowserContext x)
            {
                return x.CheckBoxesWithName("defendants").ToList();
            }
            public static IAmGenericInputThatCanBeChanged AnswerType(IBrowserContext x)
            {
                return x.InputWithLabel("Answer Type:");
            }
            public static IAmGenericInputThatCanBeChanged AnswerDate(IBrowserContext x)
            {
                return x.InputWithLabel("Answer Date:");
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
        }
	}
}