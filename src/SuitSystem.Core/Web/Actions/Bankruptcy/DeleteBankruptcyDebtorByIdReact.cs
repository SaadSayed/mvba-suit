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
    public sealed class DeleteBankruptcyDebtorByIdReact : RequestHandler<DeleteBankruptcyDebtorByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyDebtorByIdReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(string debtorId)
        {
            return _mediator.Send(new DeleteBankruptcyParticipantByIdReact.Request(debtorId)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var participant = _mediator.GetParticipant(request.DebtorId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.Debtor)
            {
                return Alert.Failure("This participant is not a " + BankruptcyParticipantType.Debtor.Description + ".");
            }
            return Delete(request.DebtorId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string debtorId)
            {
                DebtorId = debtorId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string DebtorId { get; }
        }
    }
}