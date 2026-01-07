using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	[UsedImplicitly]
	public sealed class UserKeyValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
        private static void Validate(DomainEntity entity)
		{
			if (!(entity is User user))
			{
				return;
			}

			if (user.Key?.IsNormalized() == false)
			{
				return;
			}

			user.Key = User.CreateKey(user.LoginName);
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity);
		}
	}
}