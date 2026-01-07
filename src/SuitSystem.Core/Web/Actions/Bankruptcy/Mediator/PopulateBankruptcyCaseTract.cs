using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyCaseTract : RequestHandler<PopulateBankruptcyCaseTract.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyCaseTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert Populate(IHavePopulateBankruptcyTractFields source, BankruptcyTract bankruptcyTract)
        {
            if (!source.IsValid<BankruptcyTract>(out var alert))
            {
                return alert;
            }

            bankruptcyTract.LegalDescription = source.PropertyDescription?.Trim();
            bankruptcyTract.AssessedName = source.AssessedName?.Trim();
            bankruptcyTract.AccountNumber = source.AccountNumber.Trim().EmptyToNull();
            bankruptcyTract.AccountType = PropertyAccountType.GetFor(source.PropertyTypeKey).OrDefault();
            bankruptcyTract.SitusAddress = _mediator.Send(new ConvertToAddress.Request(source.SitusAddress)).Result;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.TractModel, request.BankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] IHavePopulateBankruptcyTractFields tractModel, [CanBeNull] BankruptcyTract bankruptcyTract = null)
            {
                TractModel = tractModel;
                BankruptcyTract = bankruptcyTract;
            }

            public IHavePopulateBankruptcyTractFields TractModel { get; }
            public BankruptcyTract BankruptcyTract { get; }
        }
    }
}