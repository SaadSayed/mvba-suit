using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetNonMvbaClients : RequestHandler<GetNonMvbaClients.Request, IEnumerable<Party>>
    {
        public static IEnumerable<Party> Get(Tract tract)
        {
            var @case = tract.Case;
            var nonMvbaClients = tract.NonMvbaClients.Select(x => x.Party);
            var parties = @case.Parties.Where(x => x.ClientType == ClientType.NonMvbaClient);
            return parties.Except(nonMvbaClients);
        }

        protected override IEnumerable<Party> Handle(Request request)
        {
            return Get(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Party>>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}