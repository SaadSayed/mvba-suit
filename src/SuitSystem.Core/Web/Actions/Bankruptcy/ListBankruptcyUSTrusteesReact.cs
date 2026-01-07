using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ListBankruptcyUSTrusteesReact : RequestHandler<ListBankruptcyUSTrusteesReact.Request, ReactResponseListModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyUSTrusteesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyParticipantReactModel> Get(string bankruptcyCaseId)
        {
            var participantResult = _mediator.Send(new ListBankruptcyParticipantsReact.Request(bankruptcyCaseId)).Result;
            if (!participantResult.Alert.IsSuccess())
            {
                return participantResult;
            }
            var items = participantResult.Items
                .Where(x=>x.ParticipantType.Key == BankruptcyParticipantType.USTrustee.Key)
                .ToList();
            return new ReactResponseListModel<BankruptcyParticipantReactModel>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<BankruptcyParticipantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyParticipantReactModel>(null, alert);
            }
            return Get(request.BankruptcyCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyParticipantReactModel>>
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