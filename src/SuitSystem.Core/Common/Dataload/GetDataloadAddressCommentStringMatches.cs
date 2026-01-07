using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadAddressCommentStringMatches : RequestHandler<GetDataloadAddressCommentStringMatches.Request, IEnumerable<StringMatch>>
    {
        public const string Key = "comments";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadAddressCommentStringMatches(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private IEnumerable<StringMatch> Get()
        {
            foreach (var item in _ravenDbRepository.Get<DataloadAddressMappingStrings>(Key)?.StringMatches ?? new List<StringMatch>())
            {
                yield return item;
            }

            foreach (var variant in _mediator.Send(new GetDataloadAddressUndeliverableStringMatches.Request()).Result)
            {
                yield return variant;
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