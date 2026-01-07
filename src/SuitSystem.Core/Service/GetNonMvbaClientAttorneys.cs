using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetNonMvbaClientAttorneys : RequestHandler<GetNonMvbaClientAttorneys.Request, IList<NonMvbaAttorney>>
    {
        public static IList<NonMvbaAttorney> Get(Case @case)
        {
            return @case.Parties
                .Select(x => x.ExternalAttorney)
                .Where(x => x?.IsValid() == true)
                .Distinct()
                .ToList();
        }

        protected override IList<NonMvbaAttorney> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<NonMvbaAttorney>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}