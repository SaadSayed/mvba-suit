using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetLastCitationIfByPostingOrPublication : RequestHandler<GetLastCitationIfByPostingOrPublication.Request, string>
    {
        private static string Get(Case @case)
        {
            var citations = new HashSet<string>();
            foreach (var defendant in @case.ActiveDefendants)
            {
                var citation = defendant.CitationHistory.OrderByDescending(x => x.CitationDate).FirstOrDefault();
                if (!(citation?.ServiceType is null) && (citation.ServiceType == ServiceType.CitationByPosting || citation.ServiceType == ServiceType.CitationByPublication))
                {
                    citations.Add(citation.ServiceType.Description);
                }
            }

            return citations.FirstOrDefault();
        }

        protected override string Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}