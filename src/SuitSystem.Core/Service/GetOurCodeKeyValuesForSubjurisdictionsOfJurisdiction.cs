using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetOurCodeKeyValuesForSubjurisdictionsOfJurisdiction : RequestHandler<GetOurCodeKeyValuesForSubjurisdictionsOfJurisdiction.Request, List<KeyValue>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetOurCodeKeyValuesForSubjurisdictionsOfJurisdiction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<KeyValue> Get(string jurisdictionKey)
        {
            return _mediator.GetJurisdiction(jurisdictionKey).Subjurisdictions
                .Where(x => x.Active)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => new KeyValue(x.SubjurisdictionCode, $"{x.ContractSortName}  ({x.SubjurisdictionCode})")).ToList();
        }

        protected override List<KeyValue> Handle(Request request)
        {
            return Get(request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<KeyValue>>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            public string JurisdictionKey { get; }
        }
    }
}