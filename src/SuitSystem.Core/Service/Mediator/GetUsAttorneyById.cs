using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetUsAttorneyById : RequestHandler<GetUsAttorneyById.Request, USAttorney>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUsAttorneyById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override USAttorney Handle(Request request)
        {
            return _repository
                .Get<USAttorney>(request.UsAttorneyId);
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