using System;
using System.Threading;

using FluentBrowserAutomation;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitCaseNewPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SuitCaseNewPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SuitCaseNewPageWrapper FillMinimalFields()
		{
			SetDefendantStyling("Bob D Jones");
			SelectAnyFilingCounty();
			SelectAnyLegalAssistant();
			return this;
		}

		public SuitCaseNewPageWrapper FillMinimalFieldsWithCounty(string county)
		{
			SetDefendantStyling("Bob D Jones");
			this.UiState(x => x.InputWithLabel("County: ").SetTo(county));
			SelectAnyLegalAssistant();
			return this;
		}

		public SuitCaseNewPageWrapper FillMinimalFieldsWithCountyAndSigningAttorney(string county, string attorney)
		{
			SetDefendantStyling("Bob D Jones");
			this.UiState(x => x.InputWithLabel("County: ").SetTo(county));
			this.UiState(x => x.InputWithLabel("Signing Attorney: ").SetTo(attorney));
			SelectAnyLegalAssistant();
			return this;
		}

		public SuitCaseEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<Case>();
			this.UiState(x => x.WaitForSpinnerToHide());
			new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(2));
			var mediator = IoCUtility.GetInstance<IMediator>();
			string controlNumber = null;
			this.UiState(
				x => controlNumber = x.InputWithLabel("Control Number:").Text()
			);
			if (!(controlNumber is null))
			{
				this.UiState(
					x => x.WaitUntil(y => mediator.Send(new GetSuitCaseByControlNumber.Request(controlNumber)).Result != null) // *** do not replace != with is check here
				);
			}

			return new SuitCaseEditPageWrapper(this);
		}

		public SuitCaseNewPageWrapper SelectAnyFilingCounty()
		{
			this.UiState(x => x.InputWithLabel("County: ").SelectAnyOptionExcept("Select"));
			return this;
		}

		public SuitCaseNewPageWrapper SelectAnyLegalAssistant()
		{
			this.UiState(x => x.InputWithLabel("Legal Assistant: ").SelectAnyOptionExcept("Select"));
			return this;
		}

		public SuitCaseNewPageWrapper SetCauseNumber(string causeNumber)
		{
			this.UiState(
				x => x.InputWithLabel("Cause Number:").SetTo(causeNumber)
				);
			return this;
		}

		public SuitCaseNewPageWrapper SetCounty(string countyName)
		{
			this.UiState(
				x => x.InputWithLabel("County:").SetTo(countyName)
				);
			return this;
		}

		public SuitCaseNewPageWrapper SetCourtNumber(string courtNumber)
		{
			this.UiState(
				x => x.WaitUntil(y =>
				{
					try
					{
						return y.DropDownListWithLabel("Court Number:").HasOption(courtNumber);
					}
					catch (NullReferenceException)
					{
						return false;
					}
				}),
				x => x.InputWithLabel("Court Number:").SetTo(courtNumber)
				);
			return this;
		}

		public SuitCaseNewPageWrapper SetCourtType(CourtType courtType)
		{
			this.UiState(
				x => x.InputWithLabel("Court Type:").SetTo(courtType.Description)
				);
			return this;
		}

		public SuitCaseNewPageWrapper SetDateFiled(string dateFiled)
		{
			this.UiState(
				x => x.InputWithLabel("Date Filed:").SetTo(dateFiled)
				);
			return this;
		}

		public SuitCaseNewPageWrapper SetDefendantStyling(string styling)
		{
			this.UiState(x => x.InputWithLabel("Defendant Styling:").SetTo(styling));
			return this;
		}
	}
}