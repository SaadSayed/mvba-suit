using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Domain
{
    [UsedImplicitly]
    public sealed class GetCollectingForList : RequestHandler<GetCollectingForList.Request, CollectingForListBySelfCollectingStatus>
    {
        private readonly Dictionary<int, CollectingForListBySelfCollectingStatus> _builtForDocumentCache;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCollectingForList(
            IMediator mediator)
        {
            _mediator = mediator;
            _builtForDocumentCache = new Dictionary<int, CollectingForListBySelfCollectingStatus>();
        }

        private CollectingForListBySelfCollectingStatus Get(Party party)
        {
            if (!_builtForDocumentCache.TryGetValue(party.Id, out var collectingForListBySelfCollectingStatus))
            {
                var collectingForList = _mediator.Send(new BuildCollectingForList.Request(party)).Result;
                collectingForListBySelfCollectingStatus = new CollectingForListBySelfCollectingStatus(collectingForList);
                _builtForDocumentCache.Add(party.Id, collectingForListBySelfCollectingStatus);
            }

            return collectingForListBySelfCollectingStatus;
        }

        protected override CollectingForListBySelfCollectingStatus Handle(Request request)
        {
            return Get(request.Party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CollectingForListBySelfCollectingStatus>
        {
            public Request([NotNull] Party party)
            {
                Party = party;
            }

            [NotNull]
            public Party Party { get; }
        }
    }
}