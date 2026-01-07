using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteSelectedBankruptcyClaimsAgentsReact : RequestHandler<DeleteSelectedBankruptcyClaimsAgentsReact.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedBankruptcyClaimsAgentsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(IList<string> claimsAgentIds)
        {
            foreach (var id in claimsAgentIds)
            {
                var alert = _mediator.Send(new DeleteBankruptcyParticipantByIdReact.Request(id)).Result;
                if (alert.IsError())
                {
                    return alert;
                }
            }
            return Alert.Empty().BuildAlert<Participant>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            foreach (var id in request.ClaimsAgentIds)
            {
                var participant = _mediator.GetParticipant(id); // checked
                if (participant.ParticipantType != BankruptcyParticipantType.ClaimsAgent)
                {
                    return Alert.Failure("This participant is not a " + BankruptcyParticipantType.ClaimsAgent.Description + ".");
                }
            }

            return Delete(request.ClaimsAgentIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public IList<string> ClaimsAgentIds { get; } = new List<string>();
        }
    }
}