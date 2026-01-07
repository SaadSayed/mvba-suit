using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.TaxCalculation;

using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class CalculateTaxes : RequestHandler<CalculateTaxes.Request, CalculatedTaxRecordModel>
    {
        private readonly IMediator _mediator;
        private readonly ITaxCalculator _taxCalculator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateTaxes(
            ITaxCalculator taxCalculator,
            IMediator mediator)
        {
            _taxCalculator = taxCalculator;
            _mediator = mediator;
        }

        private TractTaxRecord ConvertToTractTaxRecord(TaxRecord taxRecord, Subjurisdiction subjurisdiction, PropertyAccountType propertyType)
        {
            var tractTaxRecord = _mediator.Send(new ConvertMessageTaxRecordToTractTaxRecord.Request(taxRecord, subjurisdiction)).Result;
            tractTaxRecord.TractPropertyAccount = new TractPropertyAccount
            {
                AccountType = propertyType
            };
            return tractTaxRecord;
        }

        private TractTaxRecord ConvertToTractTaxRecord(DataloadAccountTaxRecord taxRecord, Subjurisdiction subjurisdiction)
        {
            var tractTaxRecord = _mediator.Send(new ConvertDataloadAccountTaxRecordToTractTaxRecord.Request(taxRecord, subjurisdiction)).Result;
            tractTaxRecord.TractPropertyAccount = new TractPropertyAccount
            {
                AccountType = PropertyAccountType.GetFor(taxRecord.PropertyType)
            };
            return tractTaxRecord;
        }

        private CalculatedTaxRecordModel Calculate(IConvertibleToTaxRecordDto taxRecord, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate)
        {
            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(taxRecord, includeSuitFees, calculationDate, judgmentDate)).Result;
            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(taxRecord.Subjurisdiction, calculationDate, taxRecord.TaxYear)).Result;
            var calculationResult = _taxCalculator.Calculate(taxRecordDto, rateSchedule);
            var calculatedTractTaxRecordModel = _mediator.Send(new ConvertTaxRecordDtoToCalculatedTaxRecordModel.Request(calculationResult, taxRecord.Subjurisdiction, taxRecord.Subjurisdiction.DisplayOrderNumber, taxRecord.Id)).Result;
            return calculatedTractTaxRecordModel;
        }

        protected override CalculatedTaxRecordModel Handle(Request request)
        {
            var taxRecordDto = request.TaxRecordDto;
            if (!(request.TaxRecord is null))
            {
                taxRecordDto = ConvertToTractTaxRecord(request.TaxRecord, request.Subjurisdiction, request.PropertyType);
            }
            else if (!(request.DataloadAccountTaxRecord is null))
            {
                taxRecordDto = ConvertToTractTaxRecord(request.DataloadAccountTaxRecord, request.Subjurisdiction);
            }

            return Calculate(taxRecordDto, request.IncludeSuitFees, request.CalculationDate, request.JudgmentDate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CalculatedTaxRecordModel>
        {
            public Request(IConvertibleToTaxRecordDto taxRecordDto, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate)
                : this(includeSuitFees, calculationDate, judgmentDate, null, taxRecordDto.TractPropertyAccount.AccountType)
            {
                TaxRecordDto = taxRecordDto;
            }

            public Request([NotNull] TaxRecord taxRecord, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate, [NotNull] Subjurisdiction subjurisdiction, PropertyAccountType accountType)
                : this(includeSuitFees, calculationDate, judgmentDate, subjurisdiction, accountType)
            {
                TaxRecord = taxRecord;
            }

            public Request([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate, [NotNull] Subjurisdiction subjurisdiction)
                : this(includeSuitFees, calculationDate, judgmentDate, subjurisdiction, PropertyAccountType.GetFor(dataloadAccountTaxRecord.PropertyType))
            {
                DataloadAccountTaxRecord = dataloadAccountTaxRecord;
            }

            private Request(bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate, Subjurisdiction subjurisdiction, PropertyAccountType propertyType)
            {
                IncludeSuitFees = includeSuitFees;
                CalculationDate = calculationDate;
                JudgmentDate = judgmentDate;
                Subjurisdiction = subjurisdiction;
                PropertyType = propertyType;
            }

            [CanBeNull]
            public DataloadAccountTaxRecord DataloadAccountTaxRecord { get; }
            [CanBeNull]
            public TaxRecord TaxRecord { get; }
            public IConvertibleToTaxRecordDto TaxRecordDto { get; }
            public bool IncludeSuitFees { get; }
            public CalculationDate CalculationDate { get; }
            public DateTime? JudgmentDate { get; }
            [CanBeNull]
            public Subjurisdiction Subjurisdiction { get; }
            public PropertyAccountType PropertyType { get; }
        }
    }
}