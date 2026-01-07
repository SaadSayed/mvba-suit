using System.Collections.Generic;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    public class JurisdictionCache : KeyedEntityCache<Jurisdiction>
    {
        internal JurisdictionCache(IMediator mediator, bool fetchMissing = true)
            : base(
                id => mediator.Send(new GetJurisdictionById.Request(id)).Result,
                key => mediator.Send(new TryGetJurisdictionByKey.Request(key)).Result,
                () => mediator.Send(new GetAllJurisdictions.Request(ignoreCache:true)).Result,
                fetchMissing)
        {
        }

        internal JurisdictionCache(IEnumerable<Jurisdiction> jurisdictions, IMediator mediator, bool fetchMissing = false, bool hasAll = false)
            : base(jurisdictions,
                id => mediator.Send(new GetJurisdictionById.Request(id)).Result,
                key => mediator.Send(new TryGetJurisdictionByKey.Request(key)).Result,
                () => mediator.Send(new GetAllJurisdictions.Request(ignoreCache:true)).Result,
                fetchMissing,
                hasAll)
        {
        }
    }
}