using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;

using Hold = SuitSystem.Core.Domain.Hold;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class DeleteHoldFromEnterprisePropertyAccountAsync : RequestHandler<DeleteHoldFromEnterprisePropertyAccountAsync.Request, Notification<ResultType>>
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[DebuggerStepThrough]
		public DeleteHoldFromEnterprisePropertyAccountAsync(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			return DeleteHold(Hold.CreateKey(request.HoldKey), request.LoginName, request.EnterprisePropertyAccountIds);
		}

		private Notification<ResultType> DeleteHold(string holdKey, string loginName, IList<string> enterprisePropertyAccountIds)
		{
			var accounts = _mediator.GetEnterprisePropertyAccountsInOrder(enterprisePropertyAccountIds).ToList();
			var currentDateTime = _mediator.CurrentDateTime();
			var holdName = _mediator.GetHold(holdKey).Name;

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
                session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
				foreach (var account in accounts)
				{
					if (account.HoldKeys.Any(x => x == holdKey))
					{	
						// ReSharper disable once AssignNullToNotNullAttribute
						account.Holds = account.Holds.Where(x => x.HoldKey != holdKey).ToList();
						UpdateHistory(account, currentDateTime, currentDateTime, loginName, holdName);
						session.Store(account);
					}
				}
				session.SaveChanges("delete hold "+holdKey+" from enterprise property accounts");
			}

			return new Notification<ResultType>
			{
				Item = ResultType.Processed
			};
		}

		public static void UpdateHistory(ICanChangeMvbaAndClientFields account, DateTime holdDate, DateTime currentDateTime, string loginName, string holdName)
		{
            account.History.Add(new PropertyAccountHistory
			{
				CreateDate = currentDateTime,
				EventDate = holdDate,
				TypeCode = PropertyAccountHistoryType.HoldHistory.Description,
				User = loginName,
				Description = "Removed " + holdName + " hold."
			});
		}

		[DebuggerStepThrough]
		public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.DeleteHoldFromEnterprisePropertyAccountAsync;
            public string HoldKey { get; }
            public string LoginName { get; }
            public IList<string> EnterprisePropertyAccountIds { get; }

            public Request(string holdKey, string loginName, IList<string> enterprisePropertyAccountIds)
			{
				HoldKey = holdKey;
				EnterprisePropertyAccountIds = enterprisePropertyAccountIds;
				LoginName = loginName;
			}

        }
	}
}