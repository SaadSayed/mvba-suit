using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadAddressUndeliverableStringMatches : RequestHandler<GetDataloadAddressUndeliverableStringMatches.Request, IEnumerable<StringMatch>>
    {
        public const string Key = "undeliverable";
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadAddressUndeliverableStringMatches(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<StringMatch> Get()
        {
            var dataloadAddressMappingStrings = _ravenDbRepository.Get<DataloadAddressMappingStrings>(Key);
            if (dataloadAddressMappingStrings?.StringMatches is null)
            {
                return new List<StringMatch>();
            }
            return dataloadAddressMappingStrings.StringMatches
                .OrderBy(x => x.MatchType.MatchOrder)
                .ThenBy(x => x.RemoveIt ? 0 : 1);
        }

        protected override IEnumerable<StringMatch> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<StringMatch>>
        {
        }
    }
}