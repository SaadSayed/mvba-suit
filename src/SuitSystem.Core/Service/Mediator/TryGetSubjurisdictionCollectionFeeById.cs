using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSubjurisdictionCollectionFeeById : RequestHandler<TryGetSubjurisdictionCollectionFeeById.Request, SubjurisdictionCollectionFee>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSubjurisdictionCollectionFeeById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override SubjurisdictionCollectionFee Handle(Request request)
        {
            if (request.SubjurisdictionCollectionFeeId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<SubjurisdictionCollectionFee>(request.SubjurisdictionCollectionFeeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubjurisdictionCollectionFee>
        {
            public Request(int caseFeeId)
            {
                SubjurisdictionCollectionFeeId = caseFeeId;
            }

            public int SubjurisdictionCollectionFeeId { get; }
        }
    }
}