using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainJudgmentTaxRecordToRavenSuitJudgmentTaxRecord : RequestHandler<ConvertDomainJudgmentTaxRecordToRavenSuitJudgmentTaxRecord.Request, RavenSuitJudgmentTaxRecord>
    {
        private static RavenSuitJudgmentTaxRecord Convert(JudgmentTaxRecord source)
        {
            return new RavenSuitJudgmentTaxRecord
            {
                TaxRecordId = source.Id,
                SubjurisdictionId = source.Subjurisdiction.Id,
                BaseTax = source.BaseTax,
                InterestSinkingTax = source.InterestSinkingTax,
                MaintenanceOperationsTax = source.MaintenanceOperationsTax,
                TaxYear = source.TaxYear,
                DueDate = source.DueDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                FeeDue = source.FeeDue,
                FeeSource = source.FeeSource,
                PenaltyDue = source.PenaltyDue,
                InterestDue = source.InterestDue,
                TotalDue = source.TotalDue,
                DisplayOrderNumber = source.DisplayOrderNumber
            };
        }

        protected override RavenSuitJudgmentTaxRecord Handle(Request request)
        {
            return Convert(request.JudgmentTaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitJudgmentTaxRecord>
        {
            public Request(JudgmentTaxRecord judgmentTaxRecord)
            {
                JudgmentTaxRecord = judgmentTaxRecord;
            }

            public JudgmentTaxRecord JudgmentTaxRecord { get; }
        }
    }
}