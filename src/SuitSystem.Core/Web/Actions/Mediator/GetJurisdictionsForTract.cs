using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsForTract : RequestHandler<GetJurisdictionsForTract.Request, List<KeyValue>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionsForTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<KeyValue> Get(Tract tract)
        {
            return _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
                .Where(x => tract.Case.FilingCounty?.CollectableJurisdictions.Contains(x) != false)
                .Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x, false))
                .ToList();
        }

        protected override List<KeyValue> Handle(Request request)
        {
            return Get(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<KeyValue>>
        {
            public Request([NotNull] Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}