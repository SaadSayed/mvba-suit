using System.Collections.Generic;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    public class SubjurisdictionCache : KeyedEntityCache<Subjurisdiction>
    {
        public SubjurisdictionCache(IMediator mediator, bool fetchMissing = true)
            : base(
                id => mediator.Send(new GetSubjurisdictionById.Request(id)).Result,
                key => mediator.Send(new TryGetSubjurisdictionByKey.Request(key)).Result,
                () => mediator.Send(new GetAllSubjurisdictions.Request(ignoreCache:true)).Result,
                fetchMissing)
        {
        }

        internal SubjurisdictionCache(IEnumerable<Subjurisdiction> subjurisdictions, IMediator mediator, bool fetchMissing = false, bool hasAll = false)
            : base(subjurisdictions,
                id => mediator.Send(new GetSubjurisdictionById.Request(id)).Result,
                key => mediator.Send(new TryGetSubjurisdictionByKey.Request(key)).Result,
                () => mediator.Send(new GetAllSubjurisdictions.Request(ignoreCache:true)).Result,
                fetchMissing,
                hasAll)
        {
        }
    }
}