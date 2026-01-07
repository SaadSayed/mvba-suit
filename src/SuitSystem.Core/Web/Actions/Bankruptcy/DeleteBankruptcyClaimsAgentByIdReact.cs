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
    public sealed class DeleteBankruptcyClaimsAgentByIdReact : RequestHandler<DeleteBankruptcyClaimsAgentByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyClaimsAgentByIdReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(string claimsAgentId)
        {
            return _mediator.Send(new DeleteBankruptcyParticipantByIdReact.Request(claimsAgentId)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var participant = _mediator.GetParticipant(request.ClaimsAgentId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.ClaimsAgent)
            {
                return Alert.Failure("This participant is not a " + BankruptcyParticipantType.ClaimsAgent.Description + ".");
            }
            return Delete(request.ClaimsAgentId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string claimsAgentId)
            {
                ClaimsAgentId = claimsAgentId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string ClaimsAgentId { get; }
        }
    }
}