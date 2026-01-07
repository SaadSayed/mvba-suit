using System;
using System.Collections.Generic;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Persistence
{
	public sealed class BeforeSaveEventRequest : INotification
	{
		public DomainEntity Entity { get; }
		public IList<Action> ActionsToPerformOnSaveSuccess { get; }
		public Notification Result { get; }

		public BeforeSaveEventRequest(DomainEntity entity, IList<Action> actionsToPerformOnSaveSuccess, Notification result)
		{
			Entity = entity;
			ActionsToPerformOnSaveSuccess = actionsToPerformOnSaveSuccess;
			Result = result;
		}
	}
}