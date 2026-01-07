using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	[UsedImplicitly]
	public sealed class AttorneyKeyValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
        private static void Validate(DomainEntity entity)
		{
			if (!(entity is Attorney attorney))
			{
				return;
			}

			if (attorney.Key.IsNormalized() == false)
			{
				return;
			}

			attorney.Key = User.CreateKey(attorney.LoginName);
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity);
		}
	}
}