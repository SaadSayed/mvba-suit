using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateCountyRequest : INotification
	{
		public County County { get; }
		public Notification Notification { get; }

		public ValidateCountyRequest(County county, Notification notification)
		{
			County = county;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class WhenEFilingIsEnabledTheCourtCodeMustBeConfiguredValidator : NotificationHandler<ValidateCountyRequest>
	{
        private static Notification Validate(County county)
		{
			if (!county.EFilingEnabled)
			{
				return Notification.Empty;
			}

			if (!string.IsNullOrEmpty(county.EFileTexasCourt.Code))
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Please configure the eFiling Court code.");
		}

		protected override void Handle(ValidateCountyRequest notification)
		{
			notification.Notification.Add(Validate(notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenEFilingIsEnabledTheFilerTypeCodeMustBeConfiguredValidator : NotificationHandler<ValidateCountyRequest>
	{
        private static Notification Validate(County county)
		{
			if (!county.EFilingEnabled)
			{
				return Notification.Empty;
			}

			if (!string.IsNullOrEmpty(county.EFileTexasFilerType.Code))
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Please configure the eFiling Filer Type code.");
		}

		protected override void Handle(ValidateCountyRequest notification)
		{
			notification.Notification.Add(Validate(notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenEFilingIsEnabledTheCaseCategoryCodeMustBeConfiguredValidator : NotificationHandler<ValidateCountyRequest>
	{
        private static Notification Validate(County county)
		{
			if (!county.EFilingEnabled)
			{
				return Notification.Empty;
			}

			if (!string.IsNullOrEmpty(county.EFileTexasCaseCategory.Code))
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Please configure the eFiling Case Category code.");
		}

		protected override void Handle(ValidateCountyRequest notification)
		{
			notification.Notification.Add(Validate(notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenEFilingIsEnabledAtLeaseOneCaseTypeMustBeConfiguredValidator : NotificationHandler<ValidateCountyRequest>
	{
        private static Notification Validate(County county)
		{
			if (!county.EFilingEnabled)
			{
				return Notification.Empty;
			}

			if (!string.IsNullOrEmpty(county.EFileTexasSuitCaseType.Code) ||
				!string.IsNullOrEmpty(county.EFileTexasTaxWarrantCaseType.Code))
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Please configure at least one eFiling Case Type code.");
		}

		protected override void Handle(ValidateCountyRequest notification)
		{
			notification.Notification.Add(Validate(notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenEFilingIsEnabledAndSuitCaseTypeIsConfiguredAllConfiguredLegalDocumentsMustHaveADocumentTypeValidator : NotificationHandler<ValidateCountyRequest>
	{
        private static Notification Validate(County county)
		{
			if (!county.EFilingEnabled)
			{
				return Notification.Empty;
			}

			if (string.IsNullOrEmpty(county.EFileTexasSuitCaseType.Code))
			{
				return Notification.Empty;
			}

			var configuredDocuments = county.EFileTexasFilingCodeConfigurations
				.Where(x => x.CaseType == EFileTexasConfigurationType.SuitCaseType)
				.Where(x => !(x.LegalDocument is null))
				.ToList();

			var unconfigured = configuredDocuments
				.Where(x => x.EFileTexasFilingComponents.Any(y => string.IsNullOrEmpty(y.Code)))
				.ToList();

			if (!unconfigured.Any())
			{
				return Notification.Empty;
			}

			return Notification.ErrorFor("Please configure the Document Type code for " + EFileTexasConfigurationType.SuitCaseType.Description + " " + unconfigured.First().LegalDocument.DocumentType.Description + " codes.");
		}

		protected override void Handle(ValidateCountyRequest notification)
		{
			notification.Notification.Add(Validate(notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class WhenEFilingIsEnabledAndTaxWarrantCaseTypeIsConfiguredAllConfiguredLegalDocumentsMustHaveADocumentTypeValidator : NotificationHandler<ValidateCountyRequest>
	{
        private static Notification Validate(County county)
		{
			if (!county.EFilingEnabled)
			{
				return Notification.Empty;
			}

			if (string.IsNullOrEmpty(county.EFileTexasSuitCaseType.Code))
			{
				return Notification.Empty;
			}

			var configuredDocuments = county.EFileTexasFilingCodeConfigurations
				.Where(x => x.CaseType == EFileTexasConfigurationType.TaxWarrantCaseType)
				.Where(x => !(x.LegalDocument is null))
				.ToList();

			var unconfigured = configuredDocuments
				.Where(x => !x.EFileTexasFilingComponents.Any() || x.EFileTexasFilingComponents.Any(y => string.IsNullOrEmpty(y.Code)))
				.ToList();

			if (!unconfigured.Any())
			{
				return Notification.Empty;
			}

			return Notification.ErrorFor("Please configure the Document Type code for " + EFileTexasConfigurationType.TaxWarrantCaseType.Description + " " + unconfigured.First().LegalDocument.DocumentType.Description + " codes.");
		}

		protected override void Handle(ValidateCountyRequest notification)
		{
			notification.Notification.Add(Validate(notification.County));
		}
	}

	[UsedImplicitly]
	public sealed class CountyValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CountyValidator(IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is County county))
			{
				return;
			}

			_mediator.Publish(new ValidateCountyRequest(county, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}