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
    public sealed class GetBankruptcyTrusteeReact : RequestHandler<GetBankruptcyTrusteeReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyTrusteeReact(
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

            var participant = _mediator.GetParticipant(request.TrusteeId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.Trustee)
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>(null, Alert.Failure("This is not a " + BankruptcyParticipantType.Trustee.Description + "."));
            }
            return get(request.TrusteeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyParticipantReactModel>>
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