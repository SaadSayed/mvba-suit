using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadAddressCareOfStringMatches : RequestHandler<GetDataloadAddressCareOfStringMatches.Request, IEnumerable<StringMatch>>
    {
        public const string Key = "careof";
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadAddressCareOfStringMatches(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<StringMatch> Get()
        {
            foreach (var item in _ravenDbRepository.Get<DataloadAddressMappingStrings>(Key)?.StringMatches ?? new List<StringMatch>())
            {
                yield return item;
            }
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