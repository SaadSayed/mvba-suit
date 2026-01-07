using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class MarkAccountReturned : RequestHandler<MarkAccountReturned.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkAccountReturned(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Alert MarkReturned(Request request)
        {
            if (!request.ReturnDate.HasValue)
            {
                return Alert.Failure("Please enter a return date.");
            }

            var oneOffAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(request.EnterprisePropertyAccountId)).Result;
            if (!(oneOffAccount is null))
            {
                MarkReturned(request.ReturnDate.Value, oneOffAccount);
            }

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            if (enterprisePropertyAccount is null)
            {
                return Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(request.EnterprisePropertyAccountId);
            }
            var alert = MarkReturned(request.ReturnDate.Value, enterprisePropertyAccount);
            return alert;
        }

        private Alert MarkReturned(DateTime returnDate, EnterprisePropertyAccount propertyAccount)
        {
            if (propertyAccount.ReturnDate.HasValue)
            {
                return Alert.Warning("Account " + propertyAccount.AccountNumber + " already has a return date.", 400);
            }

            IList<EnterprisePropertyAccount> accounts;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                    .Where(x => x.OwnerKey == propertyAccount.OwnerKey);
                accounts = session.GetAllFrom(query).ToList();
            }

            var date = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var account in accounts)
                {
                    if (account.CurrentOwner.Address is null)
                    {
                        // shouldn't happen since we fetched them by key which includes the address
                        continue;
                    }

                    var currentUser = _mediator.CurrentUser();
                    if (!account.CurrentOwner.Address.ReturnDate.HasValue)
                    {
                        account.CurrentOwner.Address.ReturnDate = returnDate;
                    }

                    if (account.CurrentOwner.Address.ReturnType is null)
                    {
                        account.CurrentOwner.Address.ReturnType = "manual";
                    }

                    if (account.CurrentOwner.Address.ReturnedByLoginName is null)
                    {
                        account.CurrentOwner.Address.ReturnedByLoginName = currentUser.LoginName;
                    }

                    account.History.Add(new PropertyAccountHistory
                    {
                        CreateDate = date,
                        EventDate = date,
                        User = currentUser.LoginName,
                        Description = "Mail returned for: ",
                        OwnerDetails = account.CurrentOwner,
                        TypeCode = PropertyAccountHistoryType.AddressHistory.Description
                    });
                    session.Store(account);
                }

                session.SaveChanges("mark accounts returned");
            }

            return Alert.Success(accounts.Count + " accounts marked returned.");
        }

        private Alert MarkReturned(DateTime returnDate, OneOffEnterprisePropertyAccount propertyAccount)
        {
            if (propertyAccount.ReturnDate.HasValue)
            {
                return Alert.Warning("Account " + propertyAccount.AccountNumber + " already has a return date.", 400);
            }

            IList<OneOffEnterprisePropertyAccount> accounts;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<OneOffEnterprisePropertyAccount, OneOffPropertyAccountIndex>()
                    .Where(x => x.OwnerKey == propertyAccount.OwnerKey);
                accounts = session.GetAllFrom(query).ToList();
            }

            var currentUser = _mediator.CurrentUser();
            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var account in accounts)
                {
                    if (account.CurrentOwner.Address is null)
                    {
                        // shouldn't happen since we fetched them by key which includes the address
                        continue;
                    }

                    if (!account.CurrentOwner.Address.ReturnDate.HasValue)
                    {
                        account.CurrentOwner.Address.ReturnDate = returnDate;
                    }

                    if (account.CurrentOwner.Address.ReturnType is null)
                    {
                        account.CurrentOwner.Address.ReturnType = "manual";
                    }

                    if (account.CurrentOwner.Address.ReturnedByLoginName is null)
                    {
                        account.CurrentOwner.Address.ReturnedByLoginName = currentUser.LoginName;
                    }

                    session.Store(account);
                }

                session.SaveChanges("mark accounts returned");
            }

            return Alert.Success(accounts.Count + " accounts marked returned.");
        }

        protected override Alert Handle(Request request)
        {
            if (!(request.EnterprisePropertyAccountId is null))
            {
                return MarkReturned(request);
            }

            if (!(request.EnterprisePropertyAccount is null))
            {
                // ReSharper disable once PossibleInvalidOperationException
                return MarkReturned(request.ReturnDate.Value, request.EnterprisePropertyAccount);
            }

            // ReSharper disable once PossibleInvalidOperationException
            return MarkReturned(request.ReturnDate.Value, request.OneOffEnterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request()
            {
                // used by JSON mapping
            }

            public Request(DateTime returnDate, EnterprisePropertyAccount enterprisePropertyAccount)
            {
                ReturnDate = returnDate;
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public Request(DateTime returnDate, OneOffEnterprisePropertyAccount oneOffEnterprisePropertyAccount)
            {
                ReturnDate = returnDate;
                OneOffEnterprisePropertyAccount = oneOffEnterprisePropertyAccount;
            }

            public DateTime? ReturnDate { get; }
            public OneOffEnterprisePropertyAccount OneOffEnterprisePropertyAccount { get; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
            public string EnterprisePropertyAccountId { get; set; }
        }
    }
}