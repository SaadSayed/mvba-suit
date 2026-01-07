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
    public sealed class ListBankruptcyClaimantsReact : RequestHandler<ListBankruptcyClaimantsReact.Request, ReactResponseListModel<BankruptcyClaimantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyClaimantsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyClaimantReactModel> Get(BankruptcyCase bankruptcyCase)
        {

            var items = bankruptcyCase.Claimants
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x=>_mediator.Send(new ConvertToBankruptcyClaimantReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<BankruptcyClaimantReactModel>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<BankruptcyClaimantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyClaimantReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId);  // checked
            return Get(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyClaimantReactModel>>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}