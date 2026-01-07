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
    public sealed class GetBankruptcyUSTrusteeReact : RequestHandler<GetBankruptcyUSTrusteeReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyUSTrusteeReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> get(string participantId)
        {
            var result = _mediator.Send(new GetBankruptcyParticipantReact.Request(participantId)).Result;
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

            var participant = _mediator.GetParticipant(request.UsTrusteeId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.USTrustee)
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>(null, Alert.Failure("This is not a " + BankruptcyParticipantType.USTrustee.Description + "."));
            }
            return get(request.UsTrusteeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyParticipantReactModel>>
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