using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainBankruptcyClaimTaxRecordToRavenBankruptcyTaxRecord : RequestHandler<ConvertDomainBankruptcyClaimTaxRecordToRavenBankruptcyTaxRecord.Request, RavenBankruptcyClaimTaxRecord>
    {
        private static RavenBankruptcyClaimTaxRecord Convert(BankruptcyClaimTaxRecord source)
        {
            return new RavenBankruptcyClaimTaxRecord
            {
                TaxRecordId = source.Id,
                SubjurisdictionKey = source.Subjurisdiction.Key,
                BaseTax = source.BaseTax,
                DueDate = source.DueDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                TotalDue = source.TotalDue,
                PenaltyDue = source.PenaltyDue,
                InterestDue = source.InterestDue,
                TaxYear = source.TaxYear,
                InterestSinkingTax = source.InterestSinkingTax,
                MaintenanceOperationsTax = source.MaintenanceOperationsTax,
                IsEstimate = source.IsEstimate,
                ClaimType = source.ClaimType.Key,
            };
        }

        protected override RavenBankruptcyClaimTaxRecord Handle(Request request)
        {
            return Convert(request.BankruptcyClaimTaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyClaimTaxRecord>
        {
            public Request(BankruptcyClaimTaxRecord bankruptcyClaimTaxRecord)
            {
                BankruptcyClaimTaxRecord = bankruptcyClaimTaxRecord;
            }

            public BankruptcyClaimTaxRecord BankruptcyClaimTaxRecord { get; }
        }
    }
}