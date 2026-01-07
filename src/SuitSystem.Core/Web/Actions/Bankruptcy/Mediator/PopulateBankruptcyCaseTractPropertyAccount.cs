using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyCaseTractPropertyAccount : RequestHandler<PopulateBankruptcyCaseTractPropertyAccount.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyCaseTractPropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateBankruptcyPropertyAccountFields source, BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            if (!source.IsValid<BankruptcyPropertyAccount>(out var alert))
            {
                return alert;
            }
            var jurisdiction = _mediator.GetJurisdiction(source.JurisdictionKey);
            bankruptcyPropertyAccount.AccountNumber = source.AccountNumber.Trim().EmptyToNull();
            bankruptcyPropertyAccount.GeoNumber = source.GeoNumber?.Trim().EmptyToNull();
            bankruptcyPropertyAccount.Jurisdiction = jurisdiction;
            bankruptcyPropertyAccount.AccountType = PropertyAccountType.GetFor(source.PropertyTypeKey).OrDefault();

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.PropertyAccountModel, request.BankruptcyPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateBankruptcyPropertyAccountFields propertyAccountModel, BankruptcyPropertyAccount bankruptcyPropertyAccount)
            {
                PropertyAccountModel = propertyAccountModel;
                BankruptcyPropertyAccount = bankruptcyPropertyAccount;
            }

            public IHavePopulateBankruptcyPropertyAccountFields PropertyAccountModel { get; }
            public BankruptcyPropertyAccount BankruptcyPropertyAccount { get; }
        }
    }
}