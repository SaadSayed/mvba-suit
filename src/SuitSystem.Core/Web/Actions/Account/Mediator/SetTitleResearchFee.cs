using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class SetTitleResearchFee : RequestHandler<SetTitleResearchFee.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetTitleResearchFee(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Set(IEnumerable<Tract> tracts, Case @case)
        {
            var caseFee = _mediator.Send(new GetSuitCaseTractTitleResearchFee.Request(tracts)).Result;
            if (@case.SuitType == SuitType.Suit && caseFee.Amount > 0)
            {
                @case.CaseFees.Add(caseFee);
            }
        }

        protected override void Handle(Request request)
        {
            Set(request.Tracts, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IEnumerable<Tract> tracts, Case @case)
            {
                Tracts = tracts;
                Case = @case;
            }

            public IEnumerable<Tract> Tracts { get; }
            public Case Case { get; }
        }
    }
}