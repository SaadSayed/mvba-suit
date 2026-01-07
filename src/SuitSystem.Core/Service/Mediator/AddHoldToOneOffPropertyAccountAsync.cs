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
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;

using Hold = SuitSystem.Core.Domain.Hold;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class AddHoldToOneOffPropertyAccountAsync : RequestHandler<AddHoldToOneOffPropertyAccountAsync.Request, Notification<ResultType>>
	{
		private readonly IMediator _mediator;

		private readonly IRavenDbRepository _ravenDbRepository;

		[DebuggerStepThrough]
		public AddHoldToOneOffPropertyAccountAsync(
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
				request.OneOffPropertyAccountIds,
				request.UserLoginName
			);
		}

		private Notification<ResultType> SaveHold(DateTime holdDate, string holdKey, IEnumerable<string> oneOffPropertyAccountIds, string userLoginName)
		{
			Dictionary<string,OneOffEnterprisePropertyAccount> accounts;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				accounts = session.Load<OneOffEnterprisePropertyAccount>(oneOffPropertyAccountIds);
			}

			var currentDateTime = _mediator.CurrentDateTime();
			var holdName = _mediator.GetHold(holdKey).Name;

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
                session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
                foreach (var account in accounts.Values)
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
					AddHoldToEnterprisePropertyAccountAsync.UpdateHistory(account, holdDate,currentDateTime, userLoginName, holdName);
					session.Store(account);
				}

				session.SaveChanges("add hold to one-off enterprise property accounts");
			}

			return new Notification<ResultType>
			{
				Item = ResultType.Processed
			};
		}

		[DebuggerStepThrough]
		public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.AddHoldToOneOffPropertyAccountAsync;

            public Request(DateTime holdDate, string holdKey, List<string> oneOffPropertyAccountIds, string userLoginName)
			{
				HoldDate = holdDate;
				HoldKey = holdKey;
				OneOffPropertyAccountIds = oneOffPropertyAccountIds;
				UserLoginName = userLoginName;
			}

			public DateTime HoldDate { get; }
			public string HoldKey { get; }
			public List<string> OneOffPropertyAccountIds { get; }
			public string UserLoginName { get; }
		}
	}
}