using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetDisplayAccountNumberForMultipleBankruptcyPropertyAccounts : RequestHandler<GetDisplayAccountNumberForMultipleBankruptcyPropertyAccounts.Request, string>
    {
        private static string GetAccountNumber(IList<BankruptcyPropertyAccount> bankruptcyPropertyAccounts)
        {
            var accountNumber = bankruptcyPropertyAccounts.Any() ? bankruptcyPropertyAccounts.Select(x => x.AccountNumber).Distinct().Join("/") : "";
            if (accountNumber.Length > BankruptcyTractMap.AccountNumberMaxLength)
            {
                accountNumber = bankruptcyPropertyAccounts.First().AccountNumber + ", et al";
            }

            return accountNumber;
        }

        protected override string Handle(Request request)
        {
            return GetAccountNumber(request.BankruptcyPropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request([NotNull] IList<BankruptcyPropertyAccount> bankruptcyPropertyAccounts)
            {
                BankruptcyPropertyAccounts = bankruptcyPropertyAccounts;
            }

            public IList<BankruptcyPropertyAccount> BankruptcyPropertyAccounts { get; }
        }
    }
}