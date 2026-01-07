using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDisplayAccountNumberForMultipleTractPropertyAccounts : RequestHandler<GetDisplayAccountNumberForMultipleTractPropertyAccounts.Request, string>
    {
        public static string GetAccountNumber(IList<TractPropertyAccount> tractPropertyAccounts)
        {
            var accountNumber = tractPropertyAccounts.Any() ? tractPropertyAccounts.Select(x => x.AccountNumber).Distinct().Join("/") : "";
            if (accountNumber.Length > TractMap.AccountNumberMaxLength)
            {
                accountNumber = tractPropertyAccounts.First().AccountNumber + ", et al";
            }

            return accountNumber;
        }

        protected override string Handle(Request request)
        {
            return GetAccountNumber(request.TractPropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request([NotNull] IList<TractPropertyAccount> tractPropertyAccounts)
            {
                TractPropertyAccounts = tractPropertyAccounts;
            }

            public IList<TractPropertyAccount> TractPropertyAccounts { get; }
        }
    }
}