using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyTaxRecord : RequestHandler<ConvertToBankruptcyTaxRecord.Request, BankruptcyTaxRecord>
    {
        private static BankruptcyTaxRecord Convert(TaxRecord source, SubjurisdictionCache subjurisdictionCache)
        {
            var bankruptcyTaxRecord = new BankruptcyTaxRecord
            {
                BaseTax = source.BaseTax,
                CancelIndicator = CancelIndicatorType.GetFor(source.CancelIndicator).OrDefault(),
                PaidIndicator = PaidIndicatorType.GetFor(source.PaidIndicator).OrDefault(),
                InterestSinkingTax = source.InterestSinkingTax,
                MaintenanceOperationsTax = source.MaintenanceOperationsTax,
                TaxYear = source.TaxYear,
                // ReSharper disable once PossibleInvalidOperationException
                DelinquencyDate = source.DelinquencyDate.Value.ConvertToLocalDateTimeIfTimeZoneIsUTC(),
                // ReSharper disable once AssignNullToNotNullAttribute
                Subjurisdiction = subjurisdictionCache.TryGet(source.SubjurisdictionKey)
            };
            return bankruptcyTaxRecord;
        }

        protected override BankruptcyTaxRecord Handle(Request request)
        {
            return Convert(request.Source, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTaxRecord>
        {
            public Request(TaxRecord source, SubjurisdictionCache subjurisdictionCache)
            {
                Source = source;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public TaxRecord Source { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}