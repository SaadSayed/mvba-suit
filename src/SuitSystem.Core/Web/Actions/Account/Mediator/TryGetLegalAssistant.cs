using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetLegalAssistant : RequestHandler<TryGetLegalAssistant.Request, LegalAssistant>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetLegalAssistant(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public LegalAssistant Get(IEnumerable<Tract> tracts)
        {
            var legalAssistant = _mediator.Send(new TryGetJurisdictionFromFirstTractPropertyAccount.Request(tracts)).Result?.LegalAssistant;
            return _mediator.Send(new TryResolveLegalAssistantAlias.Request(legalAssistant)).Result;
        }

        protected override LegalAssistant Handle(Request request)
        {
            return Get(request.Tracts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalAssistant>
        {
            public Request(IEnumerable<Tract> tracts)
            {
                Tracts = tracts;
            }

            public IEnumerable<Tract> Tracts { get; }
        }
    }
}