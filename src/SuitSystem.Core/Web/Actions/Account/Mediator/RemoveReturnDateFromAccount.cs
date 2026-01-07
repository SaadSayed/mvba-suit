using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class RemoveReturnDateFromAccount : RequestHandler<RemoveReturnDateFromAccount.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [DebuggerStepThrough]
        public RemoveReturnDateFromAccount(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Alert RemoveReturnDate(OneOffEnterprisePropertyAccount account)
        {
            var currentUser = _mediator.CurrentUser(); 
            if (account.CurrentOwner.Address?.ReturnDate is null)
            {
                // shouldn't happen since we fetched them by key which includes the address
                return Alert.Warning("This one-off account does not have a return date.", 400);
            }
            account.CurrentOwner.Address.ReturnDate = null;
            account.CurrentOwner.Address.ReturnType = null;
            account.CurrentOwner.Address.ReturnedByLoginName = null;

            var date = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            account.History.Add(new PropertyAccountHistory
            {
                CreateDate = date,
                EventDate = date,
                User = currentUser.LoginName,
                Description = PropertyAccountHistory.MailReturnRemovedForMessage,
                OwnerDetails = account.CurrentOwner,
                TypeCode = PropertyAccountHistoryType.AddressHistory.Description
            });

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                session.Store(account);

                session.SaveChanges("remove return date from account");
            }

            return Alert.Success("Removed the return date from the one-off account.");
        }

        private Alert RemoveReturnDate([NotNull] EnterprisePropertyAccount account)
        {
            var currentUser = _mediator.CurrentUser();
            if (account.CurrentOwner.Address?.ReturnDate is null)
            {
                // shouldn't happen since we fetched them by key which includes the address
                return Alert.Warning("This account does not have a return date.", 400);
            }
            account.CurrentOwner.Address.ReturnDate = null;
            account.CurrentOwner.Address.ReturnType = null;
            account.CurrentOwner.Address.ReturnedByLoginName = null;

            var date = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            account.History.Add(new PropertyAccountHistory
            {
                CreateDate = date,
                EventDate = date,
                User = currentUser.LoginName,
                Description = PropertyAccountHistory.MailReturnRemovedForMessage,
                OwnerDetails = account.CurrentOwner,
                TypeCode = PropertyAccountHistoryType.AddressHistory.Description
            });

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                session.Store(account);

                session.SaveChanges("remove return data from account");
            }

            return Alert.Success("Removed the return date from the account.");
        }

        protected override Alert Handle(Request request)
        {
            var oneOffAccount = request.OneOffEnterprisePropertyAccount;
            if (oneOffAccount is null && !string.IsNullOrEmpty(request.EnterprisePropertyAccountId))
            {
                oneOffAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(request.EnterprisePropertyAccountId)).Result;
            }
            if (!(oneOffAccount is null))
            {
                return RemoveReturnDate(oneOffAccount);
            }

            var enterprisePropertyAccount = request.EnterprisePropertyAccount;
            if (enterprisePropertyAccount is null && !string.IsNullOrEmpty(request.EnterprisePropertyAccountId))
            {
                enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            }

            if (enterprisePropertyAccount is null)
            {
                return Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(request.EnterprisePropertyAccountId);
            }

            return RemoveReturnDate(enterprisePropertyAccount);

        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public string EnterprisePropertyAccountId { get; set; }
            public OneOffEnterprisePropertyAccount OneOffEnterprisePropertyAccount { get; set; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; set; }
        }
    }
}