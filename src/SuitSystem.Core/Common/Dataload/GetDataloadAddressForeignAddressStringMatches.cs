using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadAddressForeignAddressStringMatches : RequestHandler<GetDataloadAddressForeignAddressStringMatches.Request, IEnumerable<StringMatch>>
    {
        public const string Key = "foriegn";
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadAddressForeignAddressStringMatches(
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