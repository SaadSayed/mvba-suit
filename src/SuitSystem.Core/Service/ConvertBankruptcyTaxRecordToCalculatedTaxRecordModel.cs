using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel : RequestHandler<ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel.Request, CalculatedTaxRecordModel>
    {
        private readonly IMediator _mediator;

        private readonly ITaxCalculator _taxCalculator;

        [DebuggerStepThrough]
        public ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel(
            ITaxCalculator taxCalculator,
            IMediator mediator)
        {
            _taxCalculator = taxCalculator;
            _mediator = mediator;
        }

        private CalculatedTaxRecordModel Calculate(BankruptcyTaxRecord taxRecord, CalculationDate calculationDate)
        {
            // ReSharper disable once PossibleInvalidOperationException
            var bankruptcyFileDate = taxRecord.BankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.DateFiled;
            var year = calculationDate.Year;
            var month = calculationDate.Month;
            if (bankruptcyFileDate.HasValue)
            {
                if (taxRecord.TaxYear <= bankruptcyFileDate.Value.Year)
                {
                    var fileDate = new DateTime(bankruptcyFileDate.Value.Year, bankruptcyFileDate.Value.Month, 1);
                    var calculateDate = new DateTime(year, month, 1);
                    if (fileDate < calculateDate)
                    {
                        month = bankruptcyFileDate.Value.Month;
                        year = bankruptcyFileDate.Value.Year;
                    }
                }
            }

            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(taxRecord, new CalculationDate(year:year, month:month))).Result;
            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(taxRecord.Subjurisdiction, Math.Min(year, taxRecord.TaxYear), Math.Max(year, taxRecord.TaxYear))).Result;
            var calculationResult = _taxCalculator.Calculate(taxRecordDto, rateSchedule);
            var calculatedTractTaxRecordModel = _mediator.Send(new ConvertTaxRecordDtoToCalculatedTaxRecordModel.Request(calculationResult, taxRecord.Subjurisdiction, taxRecord.Subjurisdiction.DisplayOrderNumber, taxRecord.Id, taxRecord.IsEstimate, new DateTime(year, month, 1))).Result;
            return calculatedTractTaxRecordModel;
        }

        protected override CalculatedTaxRecordModel Handle(Request request)
        {
            return Calculate(request.TaxRecord, request.CalculationDate);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<CalculatedTaxRecordModel>
        {
            public Request(BankruptcyTaxRecord taxRecord, CalculationDate calculationDate)
            {
                TaxRecord = taxRecord;
                CalculationDate = calculationDate;
            }

            public BankruptcyTaxRecord TaxRecord { get; }
            public CalculationDate CalculationDate { get; }
        }
    }
}