using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ListBankruptcyTractPropertyAccountsReact : RequestHandler<ListBankruptcyTractPropertyAccountsReact.Request, ReactResponseListModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyTractPropertyAccountsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyPropertyAccountReactModel> Get(BankruptcyTract bankruptcyTract)
        {
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var items = bankruptcyTract.BankruptcyPropertyAccounts
                .OrderBy(x => x.AccountNumber)
                .Select(x=>_mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, x)).Result)
                .ToList();
            return new ReactResponseListModel<BankruptcyPropertyAccountReactModel>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyPropertyAccountReactModel>(null, alert);
            }
            var bankruptcyTract = _mediator.GetBankruptcyTract(request.BankruptcyTractId);  // checked
            return Get(bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyPropertyAccountReactModel>>
        {
            public Request(string bankruptcyTractId)
            {
                BankruptcyTractId = bankruptcyTractId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string BankruptcyTractId { get; }
        }
    }
}