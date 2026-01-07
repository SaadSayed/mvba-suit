using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadAddressBusinessStringMatches : RequestHandler<GetDataloadAddressBusinessStringMatches.Request, IEnumerable<StringMatch>>
    {
        public const string Key = "businessname";
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadAddressBusinessStringMatches(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<StringMatch> Get()
        {
            return _ravenDbRepository.Get<DataloadAddressMappingStrings>(Key)?.StringMatches ?? new List<StringMatch>();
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