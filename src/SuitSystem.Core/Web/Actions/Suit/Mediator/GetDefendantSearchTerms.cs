using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetDefendantSearchTerms : RequestHandler<GetDefendantSearchTerms.Request, string>
    {
        public static string Get(Case @case)
        {
            var reservedWords = new[]
            {
                " aka",
                " AKA",
                " fka",
                " FKA",
                " dba",
                " DBA",
                " fdba",
                " FDBA",
                "a/k/a",
                "A/K/A",
                "d/b/a",
                "D/B/A",
                "f/k/a",
                "F/K/A",
                "n/k/a",
                "N/K/A"
            };
            var defendantSearchTerms = @case.ActiveDefendants
                .Where(x => x.DefendantType != SuitDefendantType.FederalGovernment && x.DefendantType != SuitDefendantType.StateOfTexas)
                .SelectMany(x => new List<string>
                {
                    x.Name,
                    x.Alias,
                    x.Information
                })
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(term => string.Join(" ",
                    term.Split(' ')
                        .Where(x => !x.Equals("and", StringComparison.InvariantCultureIgnoreCase))
                        .Where(x => !x.Equals("or", StringComparison.InvariantCultureIgnoreCase))
                        .ToArray()))
                .ToArray();

            var split = defendantSearchTerms
                .SelectMany(x => x.Split(reservedWords, StringSplitOptions.RemoveEmptyEntries))
                .ToArray();
            for (var i = 0; i < split.Length; i++)
            {
                var term = split[i];
                if (term.StartsWith("aka ", StringComparison.CurrentCultureIgnoreCase) ||
                    term.StartsWith("dba ", StringComparison.CurrentCultureIgnoreCase) ||
                    term.StartsWith("fka ", StringComparison.CurrentCultureIgnoreCase))
                {
                    split[i] = split[i].Substring(4);
                }
            }

            return split
                .Select(x => x.Trim())
                .Distinct()
                .Join("\n");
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