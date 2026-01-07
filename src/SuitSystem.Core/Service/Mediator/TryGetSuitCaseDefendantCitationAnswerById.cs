using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseDefendantCitationAnswerById : RequestHandler<TryGetSuitCaseDefendantCitationAnswerById.Request, Answer>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseDefendantCitationAnswerById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Answer Handle(Request request)
        {
            if (request.AnswerId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Answer>(request.AnswerId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Answer>
        {
            public Request(int answerId)
            {
                AnswerId = answerId;
            }

            public int AnswerId { get; }
        }
    }
}