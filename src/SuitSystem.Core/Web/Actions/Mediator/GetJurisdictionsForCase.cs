using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsForCase : RequestHandler<GetJurisdictionsForCase.Request, List<KeyValue>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionsForCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<KeyValue> Get(int caseId)
        {
            var @case = _mediator.GetSuitCase(caseId);
            return _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
                .Where(x => @case.FilingCounty?.CollectableJurisdictions.Contains(x) != false)
                .Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x, false))
                .ToList();
        }

        protected override List<KeyValue> Handle(Request request)
        {
            return Get(request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<KeyValue>>
        {
            public Request(int caseId)
            {
                CaseId = caseId;
            }

            public int CaseId { get; }
        }
    }
}