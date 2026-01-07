using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class StatisticsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public StatisticsPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public StatisticsPageWrapper DisplaySummary()
		{
			this.UiState(
				x => Controls.DisplaySummaryButton(x).Click()
			);
			return this;
		}

		public MassMailStatisticsPageWrapper SelectMassMail()
		{
			this.UiState(
				x => Controls.SystemType.MassMail(x).SelectIt()
			);
			return new MassMailStatisticsPageWrapper(this);
		}

		public StatisticsPageWrapper SwitchToAllReportTypes()
		{
			this.UiState(
				x => Controls.AllReportTypes(x).SelectIt()
			);
			return this;
		}

		public StatisticsPageWrapper SwitchToSpecificReportTypes()
		{
			this.UiState(
				x => Controls.SpecificReportTypes(x).SelectIt()
			);
			return this;
		}

		public static class Controls
		{
			public static RadioOptionWrapper AllReportTypes(IBrowserContext x)
			{
				return x.RadioOptionWithNameAndValue("statisticReportType", StatisticReportTypeGranularity.AllReportTypes.Key);
			}

			public static TextBoxWrapper CreateDateFrom(IBrowserContext x)
			{
				return x.TextBoxWithId("createDateFrom");
			}

			public static TextBoxWrapper CreateDateTo(IBrowserContext x)
			{
				return x.TextBoxWithId("createDateTo");
			}

			public static AngularNavigationControlWrapper DisplayButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("Display"));
			}

			public static AngularNavigationControlWrapper DisplayDetailsButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("Display Details"));
			}

			public static AngularNavigationControlWrapper DisplaySummaryButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithText("Display Summary"));
			}

			public static TextBoxWrapper EventDateFrom(IBrowserContext x)
			{
				return x.TextBoxWithId("eventDateFrom");
			}

			public static TextBoxWrapper EventDateTo(IBrowserContext x)
			{
				return x.TextBoxWithId("eventDateTo");
			}

			public static MultiSelectDropDownListAndLabelWrapper Jurisdictions(IBrowserContext x)
			{
				return new MultiSelectDropDownListAndLabelWrapper(x, "Jurisdictions:");
			}

			public static CheckBoxWrapper ShowSubjurisdictions(IBrowserContext x)
			{
				return x.CheckBoxWithLabel("Show Subjurisdictions:");
			}

			public static RadioOptionWrapper SpecificReportTypes(IBrowserContext x)
			{
				return x.RadioOptionWithNameAndValue("statisticReportType", StatisticReportTypeGranularity.SpecificReportTypes.Key);
			}

			public static MultiSelectDropDownListAndLabelWrapper Subjurisdictions(IBrowserContext x)
			{
				return new MultiSelectDropDownListAndLabelWrapper(x, "Subjurisdictions:");
			}

			public static DivWrapper SubjurisdictionsDiv(IBrowserContext x)
			{
				return x.DivWithId("divSubjurisdictions");
			}

			public static class Bankruptcy
			{
				public static CheckBoxWrapper Documents(IBrowserContext x)
				{
					return x.CheckBoxWithId("chkBankruptcyDocuments");
				}

				public static DivWrapper DocumentTypesDiv(IBrowserContext x)
				{
					return x.DivWithId("divBankruptcyDocumentTypes");
				}

				public static AngularNavigationControlWrapper DownloadDetailsButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnDownloadBankruptcyDocumentDetails"));
				}

				public static AngularNavigationControlWrapper DownloadStatusDetailsButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnDownloadBankruptcyStatusDetails"));
				}

				public static AngularNavigationControlWrapper DownloadSummaryButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnDownloadBankruptcySummary"));
				}

				public static CheckBoxWrapper Status(IBrowserContext x)
				{
					return x.CheckBoxWithId("chkBankruptcyStatus");
				}

				public static DivWrapper StatusTypesDiv(IBrowserContext x)
				{
					return x.DivWithId("divBankruptcyStatusTypes");
				}
			}

			public static class MassMail
			{
				public static LabelWrapper IncludeHistoryLabel(IBrowserContext x)
				{
					return x.LabelWithText("Include history");
				}
			}

			public static class Suit

			{
				public static CheckBoxWrapper Documents(IBrowserContext x)
				{
					return x.CheckBoxWithId("chkSuitDocuments");
				}

				public static DivWrapper DocumentTypesDiv(IBrowserContext x)
				{
					return x.DivWithId("divSuitDocumentTypes");
				}

				public static AngularNavigationControlWrapper DownloadDetailsButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnDownloadSuitDetails"));
				}

				public static AngularNavigationControlWrapper DownloadSummaryButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnDownloadSuitSummary"));
				}

				public static CheckBoxWrapper Letters(IBrowserContext x)
				{
					return x.CheckBoxWithId("chkSuitLetters");
				}

				public static MultiSelectDropDownListAndLabelWrapper LetterTypes(IBrowserContext x)
				{
					return new MultiSelectDropDownListAndLabelWrapper(x, id:"suitLetterTypes");
				}

				public static DivWrapper LetterTypesDiv(IBrowserContext x)
				{
					return x.DivWithId("divSuitLetterTypes");
				}

				public static CheckBoxWrapper Resales(IBrowserContext x)
				{
					return x.CheckBoxWithId("chkSuitResales");
				}

				public static CheckBoxWrapper Sales(IBrowserContext x)
				{
					return x.CheckBoxWithId("chkSuitSales");
				}

				public static CheckBoxWrapper Status(IBrowserContext x)
				{
					return x.CheckBoxWithId("chkSuitStatus");
				}

				public static MultiSelectDropDownListAndLabelWrapper StatusTypes(IBrowserContext x)
				{
					return new MultiSelectDropDownListAndLabelWrapper(x, id:"suitStatusTypes");
				}

				public static DivWrapper StatusTypesDiv(IBrowserContext x)
				{
					return x.DivWithId("divSuitStatusTypes");
				}
			}

			public static class SystemType
			{
				public static RadioOptionWrapper Bankruptcies(IBrowserContext x)
				{
					return x.RadioOptionWithId("systemType_bankruptcies");
				}

				public static RadioOptionWrapper MassMail(IBrowserContext x)
				{
					return x.RadioOptionWithId("systemType_massmail");
				}

				public static RadioOptionWrapper Suits(IBrowserContext x)
				{
					return x.RadioOptionWithId("systemType_suits");
				}
			}
		}
	}
}