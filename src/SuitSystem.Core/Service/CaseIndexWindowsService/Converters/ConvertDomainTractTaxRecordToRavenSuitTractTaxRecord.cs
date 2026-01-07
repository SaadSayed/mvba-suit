using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainTractTaxRecordToRavenSuitTractTaxRecord : RequestHandler<ConvertDomainTractTaxRecordToRavenSuitTractTaxRecord.Request, RavenSuitTractTaxRecord>
    {
        private static RavenSuitTractTaxRecord Convert(TractTaxRecord source)
        {
            return new RavenSuitTractTaxRecord
            {
                TaxRecordId = source.Id,
                SubjurisdictionKey = source.Subjurisdiction.Key,
                BaseTax = source.BaseTax,
                TaxYear = source.TaxYear,
                CancelIndicator = source.CancelIndicator,
                PaidIndicator = source.PaidIndicator,
                DelinquencyDate = source.DelinquencyDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                EnterprisePropertyAccountId = source.EnterprisePropertyAccountId,
                InterestSinkingTax = source.InterestSinkingTax,
                IsMobileHome = source.IsMobileHome,
                MaintenanceOperationsTax = source.MaintenanceOperationsTax,
                RollbackIndicatorType = source.RollbackIndicatorType
            };
        }

        protected override RavenSuitTractTaxRecord Handle(Request request)
        {
            return Convert(request.TractTaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitTractTaxRecord>
        {
            public Request(TractTaxRecord tractTaxRecord)
            {
                TractTaxRecord = tractTaxRecord;
            }

            public TractTaxRecord TractTaxRecord { get; }
        }
    }
}