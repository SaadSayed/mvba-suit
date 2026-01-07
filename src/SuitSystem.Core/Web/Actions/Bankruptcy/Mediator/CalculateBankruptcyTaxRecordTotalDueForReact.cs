using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class CalculateBankruptcyTaxRecordTotalDueForReact : RequestHandler<CalculateBankruptcyTaxRecordTotalDueForReact.Request, BankruptcyTaxRecordReactModel>
    {
        private readonly IMediator _mediator;
        private readonly ITaxCalculator _taxCalculator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateBankruptcyTaxRecordTotalDueForReact(
            IMediator mediator,
            ITaxCalculator taxCalculator)
        {
            _mediator = mediator;
            _taxCalculator = taxCalculator;
        }

        private BankruptcyTaxRecordReactModel Calculate(CalculationDate calculationDate, decimal baseTax, BankruptcyTaxRecord source)
        {
            var bankruptcyPropertyAccount = source.BankruptcyPropertyAccount;

            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(source, calculationDate)).Result;
            taxRecordDto.BaseTax = baseTax;
            if ((bankruptcyPropertyAccount.Jurisdiction.BaseTaxType).OrDefault() == BaseTaxType.Mois)
            {
                taxRecordDto.MaintenanceOperationsTax = baseTax;
                taxRecordDto.InterestSinkingTax = 0m;
            }

            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(source.Subjurisdiction, calculationDate, source.TaxYear)).Result;
            var calculatedTaxRecordDto = _taxCalculator.Calculate(taxRecordDto, rateSchedule);

            var calculated = new CalculatedTaxRecordModel
            {
                Id = source.Id,
                IsEstimate = source.IsEstimate,
                SubjurisdictionId = source.Subjurisdiction.Id,
                SubjurisdictionName = source.Subjurisdiction.ContractSortName,
                Subjurisdiction = _mediator.ToSubjurisdictionModel(source.Subjurisdiction),
                DelinquencyDate = calculatedTaxRecordDto.DelinquencyDate,
                TaxYear = calculatedTaxRecordDto.TaxYear,
                BaseTax = calculatedTaxRecordDto.BaseTax,
                MaintenanceOperationsTax = calculatedTaxRecordDto.MaintenanceOperationsTax,
                InterestSinkingTax = calculatedTaxRecordDto.InterestSinkingTax,
                FeeDue = calculatedTaxRecordDto.FeeDue,
                PenaltyDue = calculatedTaxRecordDto.PenaltyDue,
                InterestDue = calculatedTaxRecordDto.InterestDue,
                TotalDue = calculatedTaxRecordDto.TotalDue
            };
            return GetBankruptcyTaxRecordReactModel(calculated);
        }

        public static BankruptcyTaxRecordReactModel GetBankruptcyTaxRecordReactModel(CalculatedTaxRecordModel x)
        {
            return new BankruptcyTaxRecordReactModel
            {
                Key = x.Key,
                Id = x.Id.ToString(),
                Subjurisdiction = new KeyAndDescriptionReactModel(x.Subjurisdiction),
                DelinquencyDate = x.DelinquencyDate.ToIso8601String(),
                TaxYear = x.TaxYear.ToString(),
                BaseTax = x.BaseTax.ToString(),
                MaintenanceOperationsTax = x.MaintenanceOperationsTax.ToString(),
                InterestSinkingTax = x.InterestSinkingTax.ToString(),
                FeeDue = x.FeeDue.ToString(),
                PenaltyDue = x.PenaltyDue.ToString(),
                InterestDue = x.InterestDue.ToString(),
                TotalDue = x.TotalDue.ToString(),
                IsEstimate = x.IsEstimate
            };
        }

        protected override BankruptcyTaxRecordReactModel Handle(Request request)
        {
            return Calculate(request.CalculationDate, request.BaseTax, request.BankruptcyTaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTaxRecordReactModel>
        {
            public Request(CalculationDate calculationDate, decimal baseTax, BankruptcyTaxRecord bankruptcyTaxRecord)
            {
                CalculationDate = calculationDate;
                BaseTax = baseTax;
                BankruptcyTaxRecord = bankruptcyTaxRecord;
            }

            public CalculationDate CalculationDate { get; }
            public decimal BaseTax { get; }
            public BankruptcyTaxRecord BankruptcyTaxRecord { get; }
        }
    }
}