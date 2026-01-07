using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class AddCommentToMultipleAccountsAsync : RequestHandler<AddCommentToMultipleAccountsAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRavenDbSaveService _ravenDbSaveService;

		[System.Diagnostics.DebuggerStepThrough]
		public AddCommentToMultipleAccountsAsync(
			IMediator mediator,
			IRavenDbRepository ravenDbRepository,
			IRavenDbSaveService ravenDbSaveService)
		{
			_mediator = mediator;
			_ravenDbRepository = ravenDbRepository;
			_ravenDbSaveService = ravenDbSaveService;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.AddCommentToMultipleAccountsAsync;
            public Request(string jurisdictionKey, string accountNumber, PropertyAccountHistory comment, bool applyCommentToAllAccountsForThisOwner, string userLoginName)
			{
				JurisdictionKey = jurisdictionKey;
				AccountNumber = accountNumber;
				Comment = comment;
				ApplyCommentToAllAccountsForThisOwner = applyCommentToAllAccountsForThisOwner;
				UserLoginName = userLoginName;
			}

			public string UserLoginName { get; }

			public string JurisdictionKey { get; }
			public string AccountNumber { get; }
			public PropertyAccountHistory Comment { get; }
			public bool ApplyCommentToAllAccountsForThisOwner { get; }
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			return AddComment(
				request.JurisdictionKey,
				request.AccountNumber,
				request.Comment,
				request.ApplyCommentToAllAccountsForThisOwner,
				request.UserLoginName
				);
		}

		private Notification<ResultType> AddComment(string jurisdictionKey, string accountNumber, PropertyAccountHistory comment, bool requestApplyCommentToAllAccountsForThisOwner, string requestUserLoginName)
		{
			if (comment.EventDate is null)
			{
				comment.EventDate = _mediator.CurrentDateTime();
			}

			var output = new Notification<ResultType>();

			var enterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, accountNumber);
            if (enterprisePropertyAccountId is null || enterprisePropertyAccountId.Length == 0)
            {
                return new Notification<ResultType>(Notification.ErrorFor("cannot create enterprise property account id with jurisdiction (" + (jurisdictionKey??"") + ") and account number ("+(accountNumber??"")+")"))
                {
                    Item = ResultType.Processed
                };
            }
            var account = _ravenDbRepository.Get<EnterprisePropertyAccount>(enterprisePropertyAccountId);
			if (account is null)
			{
				return new Notification<ResultType>(Notification.ErrorFor("account "+enterprisePropertyAccountId+" is not in RavenDB"))
				{
					Item = ResultType.Processed
				};
			}
			comment.User = requestUserLoginName;

            account.History.Add(comment);

			_ravenDbSaveService.Save(account);

			if (requestApplyCommentToAllAccountsForThisOwner)
			{
				IList<EnterprisePropertyAccount> accounts;
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
						.Where(x => x.OwnerKey == account.OwnerKey);
					accounts = session.GetAllFrom(query).ToList();
				}

				accounts = accounts.Where(x => x.EnterprisePropertyAccountId != account.EnterprisePropertyAccountId).ToList();
				foreach (var additionalAccount in accounts)
				{
                    additionalAccount.History.Add(comment);
					_ravenDbSaveService.Save(additionalAccount);
				}
			}

			output.Item = ResultType.Processed; // done with this message
			return output;
		}
	}
}