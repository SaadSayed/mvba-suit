using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateStateCourtRequest : INotification
	{
		public StateCourt StateCourt { get; }
		public County County { get; }
		public Notification Notification { get; }

		public ValidateStateCourtRequest(StateCourt stateCourt, County county, Notification notification)
		{
			StateCourt = stateCourt;
			County = county;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class WhenCourtCodeIsConfiguredTheFilerTypeCodeMustBeConfiguredValidator : NotificationHandler<ValidateStateCourtRequest>
	{
		private static Notification Validate(StateCourt stateCourt, County county)
		{
			if (string.IsNullOrEmpty(stateCourt.EFileTexasCourt(county)?.Code))
			{
				return Notification.Empty;
			}

			if (!string.IsNullOrEmpty(stateCourt.EFileTexasFilerType(county)?.Code))
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Please configure the eFiling Filer Type code.");
		}

		protected override void Handle(ValidateStateCourtRequest notification)
		{
			notification.Notification.Add(Validate(notification.StateCourt, notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenCourtCodeIsConfiguredTheCaseCategoryCodeMustBeConfiguredValidator : NotificationHandler<ValidateStateCourtRequest>
	{
		private static Notification Validate(StateCourt stateCourt, County county)
		{
			if (string.IsNullOrEmpty(stateCourt.EFileTexasCourt(county)?.Code))
			{
				return Notification.Empty;
			}

			if (!string.IsNullOrEmpty(stateCourt.EFileTexasCaseCategory(county)?.Code))
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Please configure the eFiling Case Category code.");
		}

		protected override void Handle(ValidateStateCourtRequest notification)
		{
			notification.Notification.Add(Validate(notification.StateCourt, notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenCourtCodeIsConfiguredAtLeaseOneCaseTypeMustBeConfiguredValidator : NotificationHandler<ValidateStateCourtRequest>
	{
		private static Notification Validate(StateCourt stateCourt, County county)
		{
			if (string.IsNullOrEmpty(stateCourt.EFileTexasCourt(county)?.Code))
			{
				return Notification.Empty;
			}

			if (!string.IsNullOrEmpty(stateCourt.EFileTexasSuitCaseType(county)?.Code) ||
				!string.IsNullOrEmpty(stateCourt.EFileTexasTaxWarrantCaseType(county)?.Code))
			{
				return Notification.Empty;
			}
			if ((string.IsNullOrEmpty(stateCourt.EFileTexasSuitCaseType(county)?.Code) ||
				string.IsNullOrEmpty(stateCourt.EFileTexasTaxWarrantCaseType(county)?.Code))
				&& (string.IsNullOrEmpty(stateCourt.EFileTexasCourt(county)?.Code) || 
                    string.IsNullOrEmpty(stateCourt.EFileTexasFilerType(county)?.Code) || 
                    string.IsNullOrEmpty(stateCourt.EFileTexasCaseCategory(county)?.Code)))
			{
				return Notification.ErrorFor("Please configure at least one eFiling Case Type code.");
			}
			return Notification.Empty;
		}

		protected override void Handle(ValidateStateCourtRequest notification)
		{
			notification.Notification.Add(Validate(notification.StateCourt, notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenCourtCodeIsConfiguredAndSuitCaseTypeIsConfiguredAllConfiguredLegalDocumentsMustHaveADocumentTypeValidator : NotificationHandler<ValidateStateCourtRequest>
	{
		private static Notification Validate(StateCourt stateCourt, County county)
		{
			if (string.IsNullOrEmpty(stateCourt.EFileTexasCourt(county)?.Code))
			{
				return Notification.Empty;
			}

			if (string.IsNullOrEmpty(stateCourt.EFileTexasSuitCaseType(county)?.Code))
			{
				return Notification.Empty;
			}

			var configuredDocuments = stateCourt.EFileTexasFilingCodeConfigurations
				.Where(x => x.County == county)
				.Where(x => x.CaseType == EFileTexasConfigurationType.SuitCaseType)
				// .Where(x => !(x.LegalDocument is null)) // not null in the db
				.ToList();

			var unconfigured = configuredDocuments
				.Where(x => !x.EFileTexasFilingComponents.Any() || x.EFileTexasFilingComponents.Any(y => string.IsNullOrEmpty(y.Code)))
				.ToList();

			if (!unconfigured.Any())
			{
				return Notification.Empty;
			}

			return Notification.ErrorFor("Please configure the Document Type code for " + EFileTexasConfigurationType.SuitCaseType.Description + " " + unconfigured.First().LegalDocument.DocumentType.Description + " codes.");
		}

		protected override void Handle(ValidateStateCourtRequest notification)
		{
			notification.Notification.Add(Validate(notification.StateCourt, notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenCourtCodeIsConfiguredAndTaxWarrantCaseTypeIsConfiguredAllConfiguredLegalDocumentsMustHaveADocumentTypeValidator : NotificationHandler<ValidateStateCourtRequest>
	{
		private static Notification Validate(StateCourt stateCourt, County county)
		{
			if (string.IsNullOrEmpty(stateCourt.EFileTexasCourt(county)?.Code))
			{
				return Notification.Empty;
			}

			if (string.IsNullOrEmpty(stateCourt.EFileTexasSuitCaseType(county)?.Code))
			{
				return Notification.Empty;
			}

			var configuredDocuments = stateCourt.EFileTexasFilingCodeConfigurations
				.Where(x => x.County == county)
				.Where(x => x.CaseType == EFileTexasConfigurationType.TaxWarrantCaseType)
				// .Where(x => !(x.LegalDocument is null)) // not null in the db
				.ToList(); 

			var unconfigured = configuredDocuments
				.Where(x => x.EFileTexasFilingComponents.Any(y => string.IsNullOrEmpty(y.Code)))
				.ToList();

			if (!unconfigured.Any())
			{
				return Notification.Empty;
			}

			return Notification.ErrorFor("Please configure the Document Type code for " + EFileTexasConfigurationType.TaxWarrantCaseType.Description + " " + unconfigured.First().LegalDocument.DocumentType.Description + " codes.");
		}

		protected override void Handle(ValidateStateCourtRequest notification)
		{
			notification.Notification.Add(Validate(notification.StateCourt, notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class StateCourtValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public StateCourtValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is StateCourt stateCourt))
			{
				return;
			}

			_mediator.Publish(new ValidateStateCourtRequest(stateCourt, stateCourt.UpdateCounty, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}