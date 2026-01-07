using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateDefendantRequest : INotification
	{
		public Defendant Defendant { get; }
		public Notification Notification { get; }

		public ValidateDefendantRequest(Defendant defendant, Notification notification)
		{
			Defendant = defendant;
			Notification = notification;
		}
	}


	public sealed class DefendantNameWith_Jr_SuffixMustHaveComma : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			return Validate(defendant.Name);
		}

		private static Notification Validate([CanBeNull] string defendantName)
		{
			if (defendantName?.EndsWith(" Jr.") == true &&
			    !defendantName.EndsWith(", Jr."))
			{
				return Notification.ErrorFor("Please separate the surname from Jr. with a comma.");
			}

			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.Individual;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	public sealed class DefendantNameMustNotContain_AKA_Name : NotificationHandler<ValidateDefendantRequest>
	{
		public Notification Validate(Defendant defendant)
		{
			if (defendant.Name.ToNonNull().IndexOf(" aka ", StringComparison.OrdinalIgnoreCase) != -1 ||
				defendant.Name.ToNonNull().IndexOf(" a/k/a ", StringComparison.OrdinalIgnoreCase) != -1 ||
				defendant.Name.ToNonNull().IndexOf(" also known as ", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return Notification.ErrorFor("Please move the AKA from the Name to the Alias field.");
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType != SuitDefendantType.FederalGovernment;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	public sealed class DefendantNameMustNotContain_FKA_Name : NotificationHandler<ValidateDefendantRequest>
	{
		public Notification Validate(Defendant defendant)
		{
			if (defendant.Name.ToNonNull().IndexOf(" fka ", StringComparison.OrdinalIgnoreCase) != -1 ||
				defendant.Name.ToNonNull().IndexOf(" f/k/a ", StringComparison.OrdinalIgnoreCase) != -1 ||
				defendant.Name.ToNonNull().IndexOf(" formerly known as ", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return Notification.ErrorFor("Please move the FKA from the Name to the Alias field.");
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType != SuitDefendantType.FederalGovernment;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	public sealed class DefendantNameMustNotContain_DBA_Name : NotificationHandler<ValidateDefendantRequest>
	{
		public Notification Validate(Defendant defendant)
		{
			if (defendant.Name.ToNonNull().IndexOf(" dba ", StringComparison.OrdinalIgnoreCase) != -1 ||
				defendant.Name.ToNonNull().IndexOf(" d/b/a ", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return Notification.ErrorFor("Please move the DBA from the Name to the Alias field.");
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType != SuitDefendantType.FederalGovernment;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	public sealed class DefendantNameFieldMustContainTheFirstNameFieldContents : NotificationHandler<ValidateDefendantRequest>
	{
		public const string ErrorMessage = "The first name of the defendant must also be in the Name field.";

		private static Notification Validate(Defendant defendant)
		{
			return Validate(defendant.GivenName, defendant.Name);
		}

		private static Notification Validate(string defendantGivenName, string defendantName)
		{
			if (defendantGivenName.IsNullOrEmpty(true))
			{
				return Notification.Empty;
			}

			if ((defendantName ?? "").Contains(defendantGivenName))
			{
				return Notification.Empty;
			}

			return Notification.ErrorFor(ErrorMessage);
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.Individual;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	public sealed class DefendantNameFieldMustContainTheMiddleNameFieldContents : NotificationHandler<ValidateDefendantRequest>
	{
		public const string ErrorMessage = "The middle name of the defendant must also be in the Name field.";

		private static Notification Validate(Defendant defendant)
		{
			return Validate(defendant.MiddleName, defendant.Name);
		}

		private static Notification Validate(string defendantMiddleName, string defendantName)
		{
			if (defendantMiddleName.IsNullOrEmpty(true))
			{
				return Notification.Empty;
			}

			if ((defendantName ?? "").Contains(defendantMiddleName))
			{
				return Notification.Empty;
			}

			return Notification.ErrorFor(ErrorMessage);
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.Individual;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}
	public sealed class DefendantNameFieldMustContainTheNameSuffixFieldContents : NotificationHandler<ValidateDefendantRequest>
	{
		public const string ErrorMessage = "The name suffix of the defendant must also be in the Name field.";

		private static Notification Validate(Defendant defendant)
		{
			return Validate(defendant.NameSuffix, defendant.Name);
		}

		private static Notification Validate(string defendantNameSuffix, string defendantName)
		{
			if (defendantNameSuffix.IsNullOrEmpty(true))
			{
				return Notification.Empty;
			}

			if ((defendantName ?? "").Contains(defendantNameSuffix))
			{
				return Notification.Empty;
			}

			return Notification.ErrorFor(ErrorMessage);
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.Individual;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	public sealed class DefendantNameMustNotContain_FDBA_Name : NotificationHandler<ValidateDefendantRequest>
	{
		public Notification Validate(Defendant defendant)
		{
			if (defendant.Name.ToNonNull().IndexOf(" fdba ", StringComparison.OrdinalIgnoreCase) != -1 ||
				defendant.Name.ToNonNull().IndexOf(" f/d/b/a ", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return Notification.ErrorFor("Please move the FDBA from the Name to the Alias field.");
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType != SuitDefendantType.FederalGovernment;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class PersonalLiabilityDefendantMustNotHaveCitationByPostingPublicationValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (defendant.ServiceType == ServiceType.CitationByPosting || defendant.ServiceType == ServiceType.CitationByPublication)
			{
				return Notification.ErrorFor("Defendant with Personal Liability cannot have Service Type of {0}", defendant.ServiceType.Description);
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return !(defendant.Capacity is null) && defendant.Capacity == Capacity.PersonalLiability;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantMustNotHaveBusinessStateValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (!(defendant.BusinessState is null))
			{
				return Notification.ErrorFor("Defendant of type {0} cannot have Business Incorporation State", defendant.DefendantType.Description);
			}
			if (!(defendant.BusinessStatus is null))
			{
				return Notification.ErrorFor("Defendant of type {0} cannot have Business Status", defendant.DefendantType.Description);
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.StateOfTexas ||
			       defendant.DefendantType == SuitDefendantType.Individual ||
			       defendant.DefendantType == SuitDefendantType.FederalGovernment;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantBusinessStateMustBeTexasWhenSecretaryOfStateTypeIsNotOutOfStateValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (!(defendant.BusinessState is null) && defendant.BusinessState.StateCode != SystemDefaults.DefaultStateCode)
			{
				return Notification.ErrorFor("Defendant Business State must be Texas when Secretary of State Type is Texas");
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return !(defendant.SecretaryOfStateType is null) && !defendant.SecretaryOfStateType.IsOutOfState;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantBusinessStateMustNotBeTexasWhenSecretaryOfStateTypeIsOutOfStateValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (!(defendant.BusinessState is null) && defendant.BusinessState.StateCode == SystemDefaults.DefaultStateCode)
			{
				return Notification.ErrorFor("Defendant Business State cannot be Texas when Secretary of State Type is Out of State");
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return !(defendant.SecretaryOfStateType is null) && defendant.SecretaryOfStateType.IsOutOfState;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantBusinessStateMustNotBeUnknownWhenSecretaryOfStateTypeIsOutOfStateValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (!(defendant.BusinessState is null) && defendant.BusinessState.StateCode == State.Unknown.StateCode)
			{
				return Notification.ErrorFor("Defendant Business State cannot be Unknown when Secretary of State Type is Out of State");
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return !(defendant.SecretaryOfStateType is null) && defendant.SecretaryOfStateType.IsOutOfState;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantMustNotHaveServicePartyValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (!(defendant.ServiceParty is null))
			{
				return Notification.ErrorFor("Defendant of type {0} cannot have Service Party", defendant.DefendantType.Description);
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.Individual;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantMustNotHaveServicePartyTypeValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (defendant.ServicePartyType != ServicePartyType.None)
			{
				return Notification.ErrorFor("Defendant of type {0} cannot have Service Party Type", defendant.DefendantType.Description);
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.Individual;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantMustNotHaveSecretaryOfStateTypeValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (defendant.ServiceType == ServiceType.SecretaryOfState)
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Defendant with Service Type {0} cannot have Secretary Of State Type", defendant.ServiceType.Description);
		}

		private static bool IsMatch(Defendant defendant)
		{
			return !(defendant.ServiceType is null) && !(defendant.SecretaryOfStateType is null);
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantTypeMustNotHaveSecretaryOfStateServiceTypeValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (!(defendant.ServiceType is null) && defendant.ServiceType == ServiceType.SecretaryOfState)
			{
				return Notification.ErrorFor("Defendant of type {0} cannot have Secretary Of State service type", defendant.DefendantType.Description);
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.StateOfTexas || 
			       defendant.DefendantType == SuitDefendantType.GenericBusiness || 
			       defendant.DefendantType == SuitDefendantType.Partnership || 
			       defendant.DefendantType == SuitDefendantType.LimitedLiabilityPartnership || 
			       defendant.DefendantType == SuitDefendantType.LimitedLiabilityLimitedPartnership || 
			       defendant.DefendantType == SuitDefendantType.FederalGovernment;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantTexasDefendantTypeMustNotHaveSecretaryOfStateServiceTypeValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (defendant.ServiceType is null || defendant.ServiceType != ServiceType.SecretaryOfState)
			{
				return Notification.Empty;
			}
			if (defendant.BusinessState is null || defendant.BusinessState.StateCode != SystemDefaults.DefaultStateCode)
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Defendant of type {0} in Texas cannot have Secretary Of State service type", defendant.DefendantType.Description);
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.Individual;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantSecretaryOfStateServiceTypeMustMatchDefendantTypeValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (defendant.ServiceType is null ||
				defendant.ServiceType != ServiceType.SecretaryOfState ||
				defendant.SecretaryOfStateType is null)
			{
				return Notification.Empty;
			}
			if (defendant.DefendantType == defendant.SecretaryOfStateType.DefendantType)
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("Defendant of type {0} cannot have Secretary Of State service type {1}", defendant.DefendantType.Description, defendant.SecretaryOfStateType.Description);
		}

		private static bool IsMatch(Defendant defendant)
		{
			return defendant.DefendantType == SuitDefendantType.LimitedPartnership ||
			       defendant.DefendantType == SuitDefendantType.LimitedLiabilityCompany ||
			       defendant.DefendantType == SuitDefendantType.Individual ||
			       defendant.DefendantType == SuitDefendantType.ForeignCorporateFiduciary ||
			       defendant.DefendantType == SuitDefendantType.Corporation;
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantMustNotHaveLienReferenceValidator : NotificationHandler<ValidateDefendantRequest>
	{
		private static Notification Validate(Defendant defendant)
		{
			if (!(defendant.LienReference is null))
			{
				return Notification.ErrorFor("Defendant with {0} Capacity cannot have Lien Reference", defendant.Capacity is null ? "Empty" : defendant.Capacity.Description);
			}
			return Notification.Empty;
		}

		private static bool IsMatch(Defendant defendant)
		{
			return !(defendant.Capacity is null) && (defendant.Capacity == Capacity.PersonalLiability || defendant.Capacity == Capacity.NoPersonalLiability);
		}

		protected override void Handle(ValidateDefendantRequest notification)
		{
			if (!IsMatch(notification.Defendant))
			{
				return;
			}
			notification.Notification.Add(Validate(notification.Defendant));
		}
	}

	[UsedImplicitly]
	public sealed class DefendantValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public DefendantValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is Defendant defendant))
			{
				return;
			}

			_mediator.Publish(new ValidateDefendantRequest(defendant, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}