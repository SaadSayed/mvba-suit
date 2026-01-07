using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Persistence
{
	[UsedImplicitly]
	public sealed class BeforeSaveSettingEventListener : NotificationHandler<BeforeSaveEventRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BeforeSaveSettingEventListener(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void OnBeforeSave(DomainEntity entity, Notification result)
		{
			if (!(entity is Setting setting))
			{
				return;
			}

			var user = _mediator.Send(new GetCurrentUser.Request()).Result;
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			if (user is null)
			{
				result.Add(Notification.ErrorFor("User is not a valid user in " + Constants.SystemName));
				return;
			}

			var currentDate = _mediator.CurrentDateTime();

			try
			{
				_mediator.Publish(new BeforeSaveSettingActionRequest(setting, user, currentDate)).Wait();
			}
			catch (Exception e)
			{
				result.Add(Notification.ErrorFor(e.Message));
			}
		}

		protected override void Handle(BeforeSaveEventRequest notification)
		{
			OnBeforeSave(notification.Entity, notification.Result);
		}
	}
}