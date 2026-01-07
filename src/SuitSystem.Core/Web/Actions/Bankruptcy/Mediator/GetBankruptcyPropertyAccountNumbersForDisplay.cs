using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyPropertyAccountNumbersForDisplay : RequestHandler<GetBankruptcyPropertyAccountNumbersForDisplay.Request, string>
    {
        public static string Get(IList<BankruptcyPropertyAccount> tractPropertyAccounts)
        {
            return tractPropertyAccounts.Any()
                ? tractPropertyAccounts.Select(x => x.AccountNumber).Distinct().Join("/")
                : "";
        }

        protected override string Handle(Request request)
        {
            return Get(request.BankruptcyTractPropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(IList<BankruptcyPropertyAccount> bankruptcyTractPropertyAccounts)
            {
                BankruptcyTractPropertyAccounts = bankruptcyTractPropertyAccounts;
            }

            public IList<BankruptcyPropertyAccount> BankruptcyTractPropertyAccounts { get; }
        }
    }
}