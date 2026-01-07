using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class CreateAccountHold : RequestHandler<CreateAccountHold.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [DebuggerStepThrough]
        public CreateAccountHold(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Alert SaveHold(string holdKey, DateTime? holdDate, string enterprisePropertyAccountId, bool applyToAllAccountsForThisOwner)
        {
            if (!holdDate.HasValue || holdKey is null)
            {
                return Alert.Failure("Please select Hold Type/Hold Date");
            }

            var holdDateValue = holdDate.Value;
            var loginName = _mediator.CurrentUser().LoginName;

            var oneOffAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(enterprisePropertyAccountId)).Result;

            if (!(oneOffAccount is null))
            {
                _mediator.Send(new AddHoldToOneOffPropertyAccountAsync.Request(holdDateValue,
                    holdKey,
                    new List<string>
                    {
                        enterprisePropertyAccountId
                    },
                    loginName)).Wait();

                if (applyToAllAccountsForThisOwner)
                {
                    List<string> accounts;
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<OneOffEnterprisePropertyAccount, OneOffPropertyAccountIndex>()
                            .Where(x => x.JurisdictionKey == oneOffAccount.JurisdictionKey)
                            .Where(x => x.OwnerKey == oneOffAccount.OwnerKey);
                        accounts = session.GetAllFrom(query).Where(x => x.EnterprisePropertyAccountId != oneOffAccount.EnterprisePropertyAccountId).Select(x => x.EnterprisePropertyAccountId).ToList();
                    }

                    if (accounts.Any())
                    {
                        _mediator.SendAsync(new AddHoldToOneOffPropertyAccountAsync.Request(holdDateValue, holdKey, accounts, loginName));
                    }
                }
            }

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountId);
            if (enterprisePropertyAccount is null)
            {
                if (oneOffAccount is null)
                {
                    return Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(enterprisePropertyAccountId);
                }
            }
            else
            {
                _mediator.Send(new AddHoldToEnterprisePropertyAccountAsync.Request(holdDateValue,
                    holdKey,
                    new List<string>
                    {
                        enterprisePropertyAccountId
                    },
                    loginName)).Wait();

                if (applyToAllAccountsForThisOwner)
                {
                    List<string> accounts;
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                            .Where(x => x.JurisdictionKey == enterprisePropertyAccount.JurisdictionKey)
                            .Where(x => x.OwnerKey == enterprisePropertyAccount.OwnerKey);
                        accounts = session.GetAllFrom(query).Where(x => x.EnterprisePropertyAccountId != enterprisePropertyAccountId).Select(x => x.EnterprisePropertyAccountId).ToList();
                    }

                    if (accounts.Any())
                    {
                        _mediator.SendAsync(new AddHoldToEnterprisePropertyAccountAsync.Request(holdDateValue, holdKey, accounts, loginName));
                    }
                }
            }

            return Alert.Success("Hold was added");
        }

        protected override Alert Handle(Request request)
        {
            return SaveHold(request.HoldKey, request.HoldDate, request.EnterprisePropertyAccountId, request.ApplyToAllAccountsForThisOwner);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string holdKey, DateTime? holdDate, string enterprisePropertyAccountId, bool applyToAllAccountsForThisOwner)
            {
                HoldKey = holdKey;
                HoldDate = holdDate;
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
                ApplyToAllAccountsForThisOwner = applyToAllAccountsForThisOwner;
            }

            public string HoldKey { get; }
            public DateTime? HoldDate { get; }
            public string EnterprisePropertyAccountId { get; }
            public bool ApplyToAllAccountsForThisOwner { get; }
        }
    }
}