using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetLawOfficerById : RequestHandler<TryGetLawOfficerById.Request, LawOfficer>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetLawOfficerById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        protected override LawOfficer Handle(Request request)
        {
            return _cachingRepository
                .TryGetById<LawOfficer>(request.LawOfficerId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LawOfficer>
        {
            public Request(int lawOfficerId)
            {
                LawOfficerId = lawOfficerId;
            }

            public int LawOfficerId { get; }
        }
    }
}