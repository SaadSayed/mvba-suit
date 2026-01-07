using System.Diagnostics;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public sealed class ValidateDomainEntityRequest : INotification
	{
		public DomainEntity DomainEntity { get; }
		public Notification Notification { get; }

		[DebuggerStepThrough]
		public ValidateDomainEntityRequest(DomainEntity domainEntity, Notification notification)
		{
			DomainEntity = domainEntity;
			Notification = notification;
		}
	}
}