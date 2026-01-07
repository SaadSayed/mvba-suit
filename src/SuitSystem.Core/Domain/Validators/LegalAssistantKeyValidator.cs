using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	[UsedImplicitly]
	public sealed class LegalAssistantKeyValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
        private static void Validate(DomainEntity entity)
		{
			if (!(entity is LegalAssistant legalAssistant))
			{
				return;
			}

			if (!legalAssistant.Key.IsNormalized())
			{
				return;
			}

			legalAssistant.Key = User.CreateKey(legalAssistant.LoginName);
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity);
		}
	}
}