using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetUsAttorneyById : RequestHandler<TryGetUsAttorneyById.Request, USAttorney>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetUsAttorneyById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override USAttorney Handle(Request request)
        {
            if (request.UsAttorneyId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<USAttorney>(request.UsAttorneyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<USAttorney>
        {
            public Request(int usAttorneyId)
            {
                UsAttorneyId = usAttorneyId;
            }

            public int UsAttorneyId { get; }
        }
    }
}