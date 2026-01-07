using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyTrusteeByIdReact : RequestHandler<DeleteBankruptcyTrusteeByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyTrusteeByIdReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(string participantId)
        {
            var result = _mediator.Send(new DeleteBankruptcyParticipantByIdReact.Request(participantId)).Result;
            return result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var participant = _mediator.GetParticipant(request.TrusteeId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.Trustee)
            {
                return Alert.Failure("This is not a " + BankruptcyParticipantType.Trustee.Description + ".");
            }
            return Delete(request.TrusteeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string trusteeId)
            {
                TrusteeId = trusteeId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string TrusteeId { get; }
        }
    }
}