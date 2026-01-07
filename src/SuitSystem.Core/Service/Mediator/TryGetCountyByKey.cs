using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCountyByKey : RequestHandler<TryGetCountyByKey.Request, County>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCountyByKey(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        private County LoadCounty(string countyKey)
        {
            if (countyKey.IsNullOrEmpty(true))
            {
                return null;
            }

            var result = _cachingRepository.TryGetByKey<County>(countyKey);
            return result;
        }

        protected override County Handle(Request request)
        {
            return LoadCounty(request.CountyKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<County>
        {
            public Request(string countyKey)
            {
                CountyKey = countyKey;
            }

            public string CountyKey { get; }
        }
    }
}