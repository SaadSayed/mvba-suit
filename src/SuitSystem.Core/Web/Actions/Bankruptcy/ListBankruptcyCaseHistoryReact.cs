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
    public sealed class ListBankruptcyCaseHistoryReact : RequestHandler<ListBankruptcyCaseHistoryReact.Request, ReactResponseListModel<BankruptcyHistoryEventReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyCaseHistoryReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyHistoryEventReactModel> Edit(BankruptcyCase bankruptcyCase)
        {
            var events = bankruptcyCase.BankruptcyCaseHistory
                    .SelectMany(x => _mediator.Send(new GetBankruptcyCaseHistoryEventReactModel.Request(x)).Result)
                    .ToList();
            return new ReactResponseListModel<BankruptcyHistoryEventReactModel>(events, Alert.Empty());
        }

        protected override ReactResponseListModel<BankruptcyHistoryEventReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyHistoryEventReactModel>
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Edit(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyHistoryEventReactModel>>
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