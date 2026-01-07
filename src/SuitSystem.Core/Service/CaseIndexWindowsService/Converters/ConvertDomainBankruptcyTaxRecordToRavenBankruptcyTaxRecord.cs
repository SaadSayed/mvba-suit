using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainBankruptcyTaxRecordToRavenBankruptcyTaxRecord : RequestHandler<ConvertDomainBankruptcyTaxRecordToRavenBankruptcyTaxRecord.Request, RavenBankruptcyTaxRecord>
    {
        private static RavenBankruptcyTaxRecord Convert(BankruptcyTaxRecord source)
        {
            var record = new RavenBankruptcyTaxRecord
            {
                TaxRecordId = source.Id,
                SubjurisdictionKey = source.Subjurisdiction.Key,
                BaseTax = source.BaseTax,
                TaxYear = source.TaxYear,
                DelinquencyDate = source.DelinquencyDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                InterestSinkingTax = source.InterestSinkingTax,
                MaintenanceOperationsTax = source.MaintenanceOperationsTax,
                IsEstimate = source.IsEstimate,
                CancelIndicator = source.CancelIndicator,
                PaidIndicator = source.PaidIndicator
            };

            return record;
        }

        protected override RavenBankruptcyTaxRecord Handle(Request request)
        {
            return Convert(request.TaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyTaxRecord>
        {
            public Request(BankruptcyTaxRecord taxRecord)
            {
                TaxRecord = taxRecord;
            }

            public BankruptcyTaxRecord TaxRecord { get; }
        }
    }
}