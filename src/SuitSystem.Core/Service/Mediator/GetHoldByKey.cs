using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetHoldByKey : RequestHandler<GetHoldByKey.Request, Hold>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetHoldByKey(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        private Hold LoadHold(string holdKey)
        {
            if (holdKey.IsNullOrEmpty(true))
            {
                return null;
            }

            var result = _cachingRepository.GetByKey<Hold>(holdKey);
            return result;
        }

        protected override Hold Handle(Request request)
        {
            return LoadHold(request.HoldKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Hold>
        {
            public Request(string holdKey)
            {
                HoldKey = holdKey;
            }

            public string HoldKey { get; }
        }
    }
}