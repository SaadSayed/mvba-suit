using System.Collections.Generic;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    public class CountyCache : KeyedEntityCache<County>
    {
        internal CountyCache(IMediator mediator, bool fetchMissing = true)
            : base(
                id => mediator.Send(new GetCountyById.Request(id)).Result,
                key => mediator.Send(new TryGetCountyByKey.Request(key)).Result,
                () => mediator.Send(new GetAllCounties.Request(ignoreCache:true)).Result,
                fetchMissing)
        {
        }

        internal CountyCache(IEnumerable<County> counties, IMediator mediator, bool fetchMissing = false, bool hasAll = false)
            : base(counties,
                id => mediator.Send(new GetCountyById.Request(id)).Result,
                key => mediator.Send(new TryGetCountyByKey.Request(key)).Result,
                () => mediator.Send(new GetAllCounties.Request(ignoreCache:true)).Result,
                fetchMissing,
                hasAll)
        {
        }
    }
}