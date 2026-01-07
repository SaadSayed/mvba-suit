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
    public sealed class GetBankruptcyCustomParticipantReact : RequestHandler<GetBankruptcyCustomParticipantReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCustomParticipantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> Get(string participantId)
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

            var participant = _mediator.GetParticipant(request.CustomParticipantId); // checked
            if (participant.ParticipantType != BankruptcyParticipantType.Custom)
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>(null, Alert.Failure("This is not a Custom Participant."));
            }
            return Get(request.CustomParticipantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyParticipantReactModel>>
        {
            public Request(string customParticipantId)
            {
                CustomParticipantId = customParticipantId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string CustomParticipantId { get; }
        }
    }
}