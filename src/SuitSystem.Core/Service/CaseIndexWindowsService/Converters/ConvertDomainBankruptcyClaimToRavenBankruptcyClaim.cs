using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainBankruptcyClaimToRavenBankruptcyClaim : RequestHandler<ConvertDomainBankruptcyClaimToRavenBankruptcyClaim.Request, RavenBankruptcyClaim>
    {
        private static RavenBankruptcyClaim Convert(BankruptcyClaim source)
        {
            return new RavenBankruptcyClaim
            {
                BaseTax = source.BaseTax,
                TotalDue = source.TotalDue,
                YearsDue = source.YearsDue,
                EstimatedYears = source.EstimatedYears,
                BankruptcyPropertyAccount = source.BankruptcyPropertyAccount.EnterprisePropertyAccountId,
                BankruptcyCaseEventId = source.BankruptcyCaseEvent.Id
            };
        }

        protected override RavenBankruptcyClaim Handle(Request request)
        {
            return Convert(request.Claim);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyClaim>
        {
            public Request(BankruptcyClaim claim)
            {
                Claim = claim;
            }

            public BankruptcyClaim Claim { get; }
        }
    }
}