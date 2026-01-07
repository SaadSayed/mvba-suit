using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetNewspaperById : RequestHandler<GetNewspaperById.Request, Newspaper>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNewspaperById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override Newspaper Handle(Request request)
        {
            return _repository
                .Get<Newspaper>(request.NewspaperId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Newspaper>
        {
            public Request(int newspaperId)
            {
                NewspaperId = newspaperId;
            }

            public int NewspaperId { get; }
        }
    }
}