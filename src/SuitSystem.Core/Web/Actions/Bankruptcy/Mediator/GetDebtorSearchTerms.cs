using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    public sealed class GetDebtorSearchTerms : RequestHandler<GetDebtorSearchTerms.Request, string>
    {
        public static string Get(BankruptcyCase bankruptcyCase)
        {
            var reservedWords = new[]
            {
                "aka",
                "AKA",
                "fka",
                "FKA",
                "dba",
                "DBA",
                "a/k/a",
                "A/K/A",
                "d/b/a",
                "D/B/A",
                "f/k/a",
                "F/K/A",
                "n/k/a",
                "N/K/A"
            };

            var debtors = bankruptcyCase.Debtors.Select(x => x.Name).ToList();
            var otherBusinessNames = bankruptcyCase.OtherBusinessNames.Select(x => x.Name).ToList();
            var otherNames = bankruptcyCase.Debtors.SelectMany(x => x.OtherNames).Select(x => x.Name).ToList();
            var searchTerms = debtors.Concat(otherBusinessNames).Concat(otherNames).ToList();
            var splitSearchTerms = new HashSet<string>();

            foreach (var term in searchTerms)
            {
                var found = false;
                foreach (var reservedWord in reservedWords)
                {
                    if (term.Contains($" {reservedWord} ") || term.EndsWith($" {reservedWord}") || term.StartsWith($"{reservedWord} "))
                    {
                        found = true;
                        term.Split(new[] { reservedWord }, StringSplitOptions.RemoveEmptyEntries).ForEach(x =>
                        {
                            if (!string.IsNullOrEmpty(x))
                            {
                                splitSearchTerms.Add(x.Trim());
                            }
                        });
                    }
                }

                if (!found && !string.IsNullOrEmpty(term))
                {
                    splitSearchTerms.Add(term.Trim());
                }
            }

            return splitSearchTerms.Join("\n");
        }

        protected override string Handle(Request request)
        {
            return Get(request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(BankruptcyCase bankruptcyCase)
            {
                BankruptcyCase = bankruptcyCase;
            }

            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}