using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Domain.Validators
{
	[UsedImplicitly]
	public sealed class LegalAssistantValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public LegalAssistantValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is Case @case))
			{
				return;
			}

			if (!(@case.LegalAssistant is null))
			{
				return;
			}

			var possibleLegalAssistant = _mediator.Send(new TryGetJurisdictionFromFirstTractPropertyAccount.Request(@case.ActiveTracts)).Result?.LegalAssistant;
			if (!(possibleLegalAssistant is null))
			{
				@case.LegalAssistant = _mediator.Send(new TryResolveLegalAssistantAlias.Request(possibleLegalAssistant)).Result;
				return;
			}
			notification.Add(Notification.ErrorFor("This case does not have a Legal Assistant."));
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}