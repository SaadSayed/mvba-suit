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
	public sealed class AddHoldToEnterprisePropertyAccountAsync : RequestHandler<AddHoldToEnterprisePropertyAccountAsync.Request, Notification<ResultType>>
	{
		private readonly IMediator _mediator;

		private readonly IRavenDbRepository _ravenDbRepository;

		[DebuggerStepThrough]
		public AddHoldToEnterprisePropertyAccountAsync(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			return SaveHold(
				request.HoldDate,
				Hold.CreateKey(request.HoldKey),
				request.EnterprisePropertyAccountIds,
				request.UserLoginName
			);
		}

		private Notification<ResultType> SaveHold(DateTime holdDate, string holdKey, IList<string> enterprisePropertyAccountIds, string userLoginName)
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
						continue;
					}

                    account.Holds.Add(new PropertyAccountHold
					{
						AlteringUser = userLoginName,
						Date = holdDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
						HoldKey = holdKey
					});

					UpdateHistory(account, holdDate, currentDateTime, userLoginName, holdName);

					session.Store(account);
				}

				session.SaveChanges("add hold to enterprise property accounts");
			}

			return new Notification<ResultType>
			{
				Item = ResultType.Processed
			};
		}

		public static void UpdateHistory(ICanChangeMvbaAndClientFields account, DateTime holdDate, DateTime eventDate, string loginName, string holdName)
		{
            account.History.Add(new PropertyAccountHistory
			{
				CreateDate = eventDate,
				EventDate = holdDate,
				TypeCode = PropertyAccountHistoryType.HoldHistory.Description,
				User = loginName,
				Description = "Added " + holdName + " hold."
			});
		}

		[DebuggerStepThrough]
		public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.AddHoldToEnterprisePropertyAccountAsync;

            public Request(DateTime holdDate, string holdKey, IList<string> enterprisePropertyAccountIds, string userLoginName)
			{
				HoldDate = holdDate;
				HoldKey = holdKey;
				EnterprisePropertyAccountIds = enterprisePropertyAccountIds;
				UserLoginName = userLoginName;
			}

			public DateTime HoldDate { get; }
			public string HoldKey { get; }
			public IList<string> EnterprisePropertyAccountIds { get; }
			public string UserLoginName { get; }
		}
	}
}