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
    public sealed class DeleteBankruptcyUSTrusteeByIdReact : RequestHandler<DeleteBankruptcyUSTrusteeByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyUSTrusteeByIdReact(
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

            var participant = _mediator.GetParticipant(request.UsTrusteeId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.USTrustee)
            {
                return Alert.Failure("This is not a " + BankruptcyParticipantType.USTrustee.Description + ".");
            }
            return Delete(request.UsTrusteeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string usTrusteeId)
            {
                UsTrusteeId = usTrusteeId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string UsTrusteeId { get; }
        }
    }
}