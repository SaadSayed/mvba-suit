using System;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ConvertTaxRecordToCalculatedTaxRecordModel : RequestHandler<ConvertTaxRecordToCalculatedTaxRecordModel.Request, CalculatedTaxRecordModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertTaxRecordToCalculatedTaxRecordModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CalculatedTaxRecordModel Convert(TaxRecord taxRecord, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate, PropertyAccountType propertyType, SubjurisdictionCache subjurisdictionCache)
        {
            var tractTaxRecord = taxRecord.MapTo<TractTaxRecord>();
            var subjurisdiction = subjurisdictionCache.TryGet(taxRecord.SubjurisdictionKey);
            tractTaxRecord.Subjurisdiction = subjurisdiction;
            tractTaxRecord.CancelIndicator = CancelIndicatorType.GetFor(taxRecord.CancelIndicator);
            tractTaxRecord.PaidIndicator = PaidIndicatorType.GetFor(taxRecord.PaidIndicator);
            tractTaxRecord.RollbackIndicatorType = RollbackIndicatorType.GetFor(taxRecord.RollbackIndicator);
            tractTaxRecord.TractPropertyAccount = new TractPropertyAccount
            {
                AccountType = propertyType
            };
            tractTaxRecord.DelinquencyDate = tractTaxRecord.DelinquencyDate.TryConvertUTCToLocalDateTime();
            tractTaxRecord.DisplayDelinquencyDate = tractTaxRecord.DisplayDelinquencyDate.TryConvertUTCToLocalDateTime();
            var calculated = _mediator.Send(new CalculateTaxes.Request(tractTaxRecord, includeSuitFees, calculationDate, judgmentDate)).Result;
            calculated.Subjurisdiction = _mediator.ToSubjurisdictionModel(subjurisdiction);
            return calculated;
        }

        protected override CalculatedTaxRecordModel Handle(Request request)
        {
            return Convert(request.TaxRecord, request.IncludeSuitFees, request.CalculationDate, request.JudgmentDate, request.PropertyType, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CalculatedTaxRecordModel>
        {
            public Request(TaxRecord taxRecord, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate, PropertyAccountType propertyType, SubjurisdictionCache subjurisdictionCache)
            {
                TaxRecord = taxRecord;
                IncludeSuitFees = includeSuitFees;
                PropertyType = propertyType;
                SubjurisdictionCache = subjurisdictionCache;
                CalculationDate = calculationDate;
                JudgmentDate = judgmentDate;
            }

            public TaxRecord TaxRecord { get; }
            public bool IncludeSuitFees { get; }
            public PropertyAccountType PropertyType { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
            public CalculationDate CalculationDate { get; }
            public DateTime? JudgmentDate { get; }
        }
    }
}