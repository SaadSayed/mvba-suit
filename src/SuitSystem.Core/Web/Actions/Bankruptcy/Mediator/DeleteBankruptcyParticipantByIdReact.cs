using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyParticipantByIdReact : RequestHandler<DeleteBankruptcyParticipantByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyParticipantByIdReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(Participant participant)
        {
            var @case = participant.BankruptcyCase;

            participant.Attorneys.ForEach(x => x.RepresentedParties.Remove(participant));
            participant.Attorneys.Clear();

            var notification = _saveService.Delete<Participant>(participant.Id);
            if (notification.IsSuccess())
            {
                @case.Participants.Remove(participant);
                _mediator.SaveToSqlServer(@case);
            }

            return notification.BuildAlert<Participant>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var participant = _mediator.GetParticipant(request.ParticipantId); // checked

            return Delete(participant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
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