using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyClaimsAgentReact : RequestHandler<GetBankruptcyClaimsAgentReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyClaimsAgentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> Edit(string claimsAgentId)
        {
            var result = _mediator.Send(new GetBankruptcyParticipantReact.Request(claimsAgentId)).Result;
            return result;
        }

        protected override ReactResponseModel<BankruptcyParticipantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>
                {
                    Alert = alert
                };
            }

            var participant = _mediator.GetParticipant(request.ParticipantId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.ClaimsAgent)
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>
                {
                    Alert = Alert.Failure("This participant is not a " + BankruptcyParticipantType.ClaimsAgent.Description + ".")
                };
            }

            return Edit(request.ParticipantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyParticipantReactModel>>
        {
            public Request(string participantId)
            {
                ParticipantId = participantId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string ParticipantId { get; }
        }
    }
}