using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;

using Hold = SuitSystem.Core.Domain.Hold;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class DeleteHoldFromOneOffPropertyAccountAsync : RequestHandler<DeleteHoldFromOneOffPropertyAccountAsync.Request, Notification<ResultType>>
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[DebuggerStepThrough]
		public DeleteHoldFromOneOffPropertyAccountAsync(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			return DeleteHold(Hold.CreateKey(request.HoldKey), request.LoginName, request.OneOffPropertyAccountIds);
		}

		private Notification<ResultType> DeleteHold(string holdKey, string loginName, IEnumerable<string> oneOffPropertyAccountIds)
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
						// ReSharper disable once AssignNullToNotNullAttribute
						account.Holds = account.Holds.Where(x => x.HoldKey != holdKey).ToList();
						DeleteHoldFromEnterprisePropertyAccountAsync.UpdateHistory(account, currentDateTime, currentDateTime, loginName, holdName);
						session.Store(account);
					}
				}

				session.SaveChanges("delete hold from one-off enterprise property accounts");
			}

			return new Notification<ResultType>
			{
				Item = ResultType.Processed
			};
		}

		[DebuggerStepThrough]
		public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.DeleteHoldFromOneOffPropertyAccountAsync;

            public Request(string holdKey, string loginName, List<string> oneOffPropertyAccountIds)
			{
				HoldKey = holdKey;
				OneOffPropertyAccountIds = oneOffPropertyAccountIds;
				LoginName = loginName;
			}

			public string HoldKey { get; }
			public string LoginName { get; }
			public List<string> OneOffPropertyAccountIds { get; }
		}
	}
}