using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Persistence
{
	public sealed class BeforeSaveSettingActionRequest : INotification
	{
		public Setting Setting { get; }
		public User User { get; }
		public DateTime CurrentDate { get; }

		public BeforeSaveSettingActionRequest(Setting setting, User user, DateTime currentDate)
		{
			Setting = setting;
			User = user;
			CurrentDate = currentDate;
		}
	}

	[UsedImplicitly]
	public sealed class AddSettingCreatedEvent : NotificationHandler<BeforeSaveSettingActionRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public AddSettingCreatedEvent(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private void Execute(Setting setting, User user, DateTime currentDate)
		{
			var settingEvent = new SettingEvent
			{
				CreateDate = currentDate,
				EventDate = currentDate,
				CreatedBy = user,
				Event = SettingEventType.SettingCreated,
				Document = DocumentType.None,
				Setting = setting
			};
			setting.SettingHistory.Add(settingEvent);
			_mediator.SaveToSqlServer(settingEvent);
		}

		// ReSharper disable once SuggestBaseTypeForParameter
		private static bool IsMatch(Setting setting)
		{
			return setting.Id == 0;
		}

		protected override void Handle(BeforeSaveSettingActionRequest notification)
		{
			if (!IsMatch(notification.Setting))
			{
				return;
			}
			Execute(notification.Setting, notification.User, notification.CurrentDate);
		}
	}

	[UsedImplicitly]
	public sealed class CaseAddedToSettingEvent : NotificationHandler<BeforeSaveSettingActionRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CaseAddedToSettingEvent(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private void Execute(Setting setting, User user, DateTime currentDate)
		{
			var judgmentCase = setting.Cases.FirstOrDefault(x => x.Id == 0);
			if (judgmentCase is null)
			{
				return;
			}

			var settingEvent = new SettingEvent
			{
				CreateDate = currentDate,
				EventDate = currentDate,
				CreatedBy = user,
				Event = SettingEventType.CaseAdded,
				ReferenceId = judgmentCase.Case.Id,
				Details = judgmentCase.Case.GetCaseNumber(),
				Document = DocumentType.None,
				Setting = setting
			};
			setting.SettingHistory.Add(settingEvent);
			_mediator.SaveToSqlServer(settingEvent);
		}

		private static bool IsMatch(Setting setting)
		{
			return setting.Cases.Any(x => x.Id == 0);
		}
		protected override void Handle(BeforeSaveSettingActionRequest notification)
		{
			if (!IsMatch(notification.Setting))
			{
				return;
			}
			Execute(notification.Setting, notification.User, notification.CurrentDate);
		}
	}
}