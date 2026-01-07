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
    public sealed class GetBankruptcyParticipantReact : RequestHandler<GetBankruptcyParticipantReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyParticipantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> Edit(Participant participant)
        {
            var model = _mediator.Send(new ConvertToBankruptcyParticipantReactModel.Request(participant)).Result;
            return new ReactResponseModel<BankruptcyParticipantReactModel>(model, Alert.Empty());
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

            return Edit(participant);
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