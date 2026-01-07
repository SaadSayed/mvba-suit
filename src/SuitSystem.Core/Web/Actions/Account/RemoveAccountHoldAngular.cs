using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class RemoveAccountHoldAngular : RequestHandler<RemoveAccountHoldAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveAccountHoldAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Alert DeleteHold(string holdKey, bool applyToAllAccountsForThisOwner, string enterprisePropertyAccountId)
        {
            var oneOffAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(enterprisePropertyAccountId)).Result;
            var loginName = _mediator.CurrentUser().LoginName;

            if (!(oneOffAccount is null))
            {
                _mediator.Send(new DeleteHoldFromOneOffPropertyAccountAsync.Request(holdKey,
                    loginName,
                    new List<string>
                    {
                        enterprisePropertyAccountId
                    })).Wait();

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
                        _mediator.SendAsync(new DeleteHoldFromOneOffPropertyAccountAsync.Request(holdKey, loginName, accounts));
                    }
                }
            }


            var account = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountId);
            if (account is null)
            {
                if (oneOffAccount is null)
                {
                    return Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(enterprisePropertyAccountId);
                }
            }
            else
            {
                _mediator.Send(new DeleteHoldFromEnterprisePropertyAccountAsync.Request(holdKey,
                    loginName,
                    new List<string>
                    {
                        enterprisePropertyAccountId
                    })).Wait();

                if (applyToAllAccountsForThisOwner)
                {
                    List<string> accounts;
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                            .Where(x => x.JurisdictionKey == account.JurisdictionKey)
                            .Where(x => x.OwnerKey == account.OwnerKey);
                        accounts = session.GetAllFrom(query).Where(x => x.EnterprisePropertyAccountId != enterprisePropertyAccountId).Select(x => x.EnterprisePropertyAccountId).ToList();
                    }

                    _mediator.SendAsync(new DeleteHoldFromEnterprisePropertyAccountAsync.Request(holdKey, loginName, accounts));
                }
            }

            return Alert.Success("Hold was removed.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return DeleteHold(request.HoldKey, request.ApplyToAllAccountsForThisOwner, request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request()
            {
                // exists so json can map to this object when the controller action is called
            }

            public Request(string holdKey, bool applyToAllAccountsForThisOwner, string enterprisePropertyAccountId)
            {
                HoldKey = holdKey;
                ApplyToAllAccountsForThisOwner = applyToAllAccountsForThisOwner;
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
            public string HoldKey { get; set; } = "";
            public bool ApplyToAllAccountsForThisOwner { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
        }
    }
}