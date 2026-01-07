using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSelectedJurisdictions : RequestHandler<GetSelectedJurisdictions.Request, List<Jurisdiction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSelectedJurisdictions(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<Jurisdiction> Get(IEnumerable<string> jurisdictionKeys)
        {
            return _mediator.GetAllJurisdictions()
                .Where(x => jurisdictionKeys.Contains(x.Key))
                .ToList();
        }

        protected override List<Jurisdiction> Handle(Request request)
        {
            return Get(request.JurisdictionKeys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<Jurisdiction>>
        {
            public Request(IEnumerable<string> jurisdictionKeys)
            {
                JurisdictionKeys = jurisdictionKeys;
            }

            public IEnumerable<string> JurisdictionKeys { get; }
        }
    }
}