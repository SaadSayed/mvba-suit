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
    public sealed class GetBankruptcyParticipantAngular : RequestHandler<GetBankruptcyParticipantAngular.Request, BankruptcyParticipantAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyParticipantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyParticipantAngularModel Edit(Participant participant)
        {
            return _mediator.Send(new ConvertToBankruptcyParticipantAngularModel.Request(participant)).Result;
        }

        protected override BankruptcyParticipantAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyParticipantAngularModel
                {
                    Alert = alert
                };
            }

            var participant = _mediator.GetParticipant(request.ParticipantId); // checked

            return Edit(participant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyParticipantAngularModel>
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