using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseParticipantById : RequestHandler<TryGetBankruptcyCaseParticipantById.Request, Participant>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseParticipantById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Participant Handle(Request request)
        {
            if (request.ParticipantId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Participant>(request.ParticipantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Participant>
        {
            public Request(int participantId)
            {
                ParticipantId = participantId;
            }

            public int ParticipantId { get; }
        }
    }
}