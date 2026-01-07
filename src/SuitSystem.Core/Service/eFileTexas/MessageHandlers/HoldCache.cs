using System.Collections.Generic;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    public class HoldCache : KeyedEntityCache<Hold>
    {
        internal HoldCache(IMediator mediator, bool fetchMissing = true)
            : base(
                id => mediator.Send(new GetHoldById.Request(id)).Result,
                key => mediator.Send(new TryGetHoldByKey.Request(key)).Result,
                () => mediator.Send(new GetAllHolds.Request(ignoreCache:true)).Result,
                fetchMissing)
        {
        }

        internal HoldCache(IEnumerable<Hold> holds, IMediator mediator, bool fetchMissing = false, bool hasAll = false)
            : base(holds,
                id => mediator.Send(new GetHoldById.Request(id)).Result,
                key => mediator.Send(new TryGetHoldByKey.Request(key)).Result,
                () => mediator.Send(new GetAllHolds.Request(ignoreCache:true)).Result,
                fetchMissing,
                hasAll)
        {
        }
    }
}