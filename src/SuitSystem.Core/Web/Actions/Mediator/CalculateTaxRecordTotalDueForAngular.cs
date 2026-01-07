using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CalculateTaxRecordTotalDueForAngular : RequestHandler<CalculateTaxRecordTotalDueForAngular.Request, List<TaxRecordAngularModel>>
    {
        private readonly IMediator _mediator;
        private readonly ITaxCalculator _taxCalculator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateTaxRecordTotalDueForAngular(
            IMediator mediator,
            ITaxCalculator taxCalculator)
        {
            _mediator = mediator;
            _taxCalculator = taxCalculator;
        }

        private List<TaxRecordAngularModel> Calculate(CalculationDate calculationDate, decimal baseTax, BankruptcyTaxRecord source)
        {
            var bankruptcyPropertyAccount = source.BankruptcyPropertyAccount;
            var calculatedTaxRecordModels = bankruptcyPropertyAccount.BankruptcyTaxRecords
                .Where(x => x.Id != source.Id)
                .Select(x => _mediator.Send(new ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel.Request(x, calculationDate)).Result)
                .ToList();

            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(source, calculationDate)).Result;
            taxRecordDto.BaseTax = baseTax;
            if ((bankruptcyPropertyAccount.Jurisdiction.BaseTaxType).OrDefault() == BaseTaxType.Mois)
            {
                taxRecordDto.MaintenanceOperationsTax = baseTax;
                taxRecordDto.InterestSinkingTax = 0m;
            }

            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(source.Subjurisdiction, calculationDate, source.TaxYear)).Result;
            var calculatedTaxRecordDto = _taxCalculator.Calculate(taxRecordDto, rateSchedule);

            calculatedTaxRecordModels.Add(new CalculatedTaxRecordModel
            {
                Id = source.Id,
                IsEstimate = source.IsEstimate,
                SubjurisdictionId = source.Subjurisdiction.Id,
                SubjurisdictionName = source.Subjurisdiction.ContractSortName,
                DelinquencyDate = calculatedTaxRecordDto.DelinquencyDate,
                TaxYear = calculatedTaxRecordDto.TaxYear,
                BaseTax = calculatedTaxRecordDto.BaseTax,
                MaintenanceOperationsTax = calculatedTaxRecordDto.MaintenanceOperationsTax,
                InterestSinkingTax = calculatedTaxRecordDto.InterestSinkingTax,
                FeeDue = calculatedTaxRecordDto.FeeDue,
                PenaltyDue = calculatedTaxRecordDto.PenaltyDue,
                InterestDue = calculatedTaxRecordDto.InterestDue,
                TotalDue = calculatedTaxRecordDto.TotalDue
            });
            return GetTaxRecordsForAngular(calculationDate, calculatedTaxRecordModels).Where(x => !x.IsTotal && (!x.IsSubTotal || x.TaxYear != source.TaxYear) && x.Id != source.Id).ToList();
        }

        private List<TaxRecordAngularModel> Calculate(CalculationDate calculationDate, decimal baseTax, TractTaxRecord source)
        {
            var tractPropertyAccount = source.TractPropertyAccount;
            var @case = tractPropertyAccount.Tract.Case;
            var calculatedTaxRecordModels = tractPropertyAccount.TractTaxRecords.Where(x => x.Id != source.Id).Select(x => _mediator.Send(new CalculateTaxes.Request(x, @case.FileDate.HasValue, calculationDate, @case.JudgmentDate)).Result).ToList();

            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(source, @case.FileDate.HasValue, calculationDate, @case.JudgmentDate)).Result;
            taxRecordDto.BaseTax = baseTax;
            if ((tractPropertyAccount.Jurisdiction.BaseTaxType).OrDefault() == BaseTaxType.Mois)
            {
                taxRecordDto.MaintenanceOperationsTax = baseTax;
                taxRecordDto.InterestSinkingTax = 0m;
            }

            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(source.Subjurisdiction, calculationDate, source.TaxYear)).Result;
            var calculatedTaxRecordDto = _taxCalculator.Calculate(taxRecordDto, rateSchedule);

            calculatedTaxRecordModels.Add(new CalculatedTaxRecordModel
            {
                Id = source.Id,
                SubjurisdictionId = source.Subjurisdiction.Id,
                SubjurisdictionName = source.Subjurisdiction.ContractSortName,
                DelinquencyDate = calculatedTaxRecordDto.DelinquencyDate,
                TaxYear = calculatedTaxRecordDto.TaxYear,
                BaseTax = calculatedTaxRecordDto.BaseTax,
                MaintenanceOperationsTax = calculatedTaxRecordDto.MaintenanceOperationsTax,
                InterestSinkingTax = calculatedTaxRecordDto.InterestSinkingTax,
                FeeDue = calculatedTaxRecordDto.FeeDue,
                PenaltyDue = calculatedTaxRecordDto.PenaltyDue,
                InterestDue = calculatedTaxRecordDto.InterestDue,
                TotalDue = calculatedTaxRecordDto.TotalDue
            });
            return GetTaxRecordsForAngular(calculationDate, calculatedTaxRecordModels).Where(x => x.IsTotal || (x.IsSubTotal && x.TaxYear == source.TaxYear) || x.Id == source.Id).ToList();
        }

        public static IEnumerable<TaxRecordAngularModel> GetTaxRecordsForAngular(CalculationDate calculationDate, IEnumerable<CalculatedTaxRecordModel> calculatedTaxRecordModels)
        {
            var taxRecords = calculatedTaxRecordModels.OrderBy(x => x.TaxYear)
                .Select(GetTaxRecordAngularModel)
                .ToList();

            var yearTotals = new List<TaxRecordAngularModel>();
            yearTotals.AddRange(taxRecords.GroupBy(x => x.TaxYear).Select(GetTaxRecordAngularModel));

            taxRecords.AddRange(yearTotals);
            taxRecords = taxRecords
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.IsSubTotal).ToList();

            if (taxRecords.Count > 0)
            {
                taxRecords.Add(new TaxRecordAngularModel
                {
                    BaseTax = yearTotals.Sum(y => y.BaseTax),
                    MaintenanceOperationsTax = yearTotals.Sum(y => y.MaintenanceOperationsTax),
                    InterestSinkingTax = yearTotals.Sum(y => y.InterestSinkingTax),
                    PenaltyDue = yearTotals.Sum(y => y.PenaltyDue),
                    InterestDue = yearTotals.Sum(y => y.InterestDue),
                    FeeDue = yearTotals.Sum(y => y.FeeDue),
                    TotalDue = yearTotals.Sum(y => y.TotalDue),
                    IsTotal = true,
                    TotalDescription = "Total Due " + calculationDate.DisplayString
                });
            }

            return taxRecords;
        }

        private static TaxRecordAngularModel GetTaxRecordAngularModel(IGrouping<int, TaxRecordAngularModel> x)
        {
            return new TaxRecordAngularModel
            {
                BaseTax = x.Sum(y => y.BaseTax),
                MaintenanceOperationsTax = x.Sum(y => y.MaintenanceOperationsTax),
                InterestSinkingTax = x.Sum(y => y.InterestSinkingTax),
                PenaltyDue = x.Sum(y => y.PenaltyDue),
                InterestDue = x.Sum(y => y.InterestDue),
                FeeDue = x.Sum(y => y.FeeDue),
                TotalDue = x.Sum(y => y.TotalDue),
                TaxYear = x.Key,
                IsSubTotal = true
            };
        }


        private static TaxRecordAngularModel GetTaxRecordAngularModel(CalculatedTaxRecordModel x)
        {
            return new TaxRecordAngularModel
            {
                Key = x.Key,
                Id = x.Id,
                SubjurisdictionId = x.SubjurisdictionId,
                SubjurisdictionName = x.SubjurisdictionName,
                DelinquencyDate = x.DelinquencyDate,
                TaxYear = x.TaxYear,
                BaseTax = x.BaseTax,
                MaintenanceOperationsTax = x.MaintenanceOperationsTax,
                InterestSinkingTax = x.InterestSinkingTax,
                FeeDue = x.FeeDue,
                PenaltyDue = x.PenaltyDue,
                InterestDue = x.InterestDue,
                TotalDue = x.TotalDue,
                IsEstimate = x.IsEstimate
            };
        }

        protected override List<TaxRecordAngularModel> Handle(Request request)
        {
            if (!(request.BankruptcyTaxRecord is null))
            {
                return Calculate(request.CalculationDate, request.BaseTax, request.BankruptcyTaxRecord);
            }

            return Calculate(request.CalculationDate, request.BaseTax, request.TractTaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<TaxRecordAngularModel>>
        {
            public Request(CalculationDate calculationDate, decimal baseTax, TractTaxRecord tractTaxRecord)
            {
                CalculationDate = calculationDate;
                BaseTax = baseTax;
                TractTaxRecord = tractTaxRecord;
            }

            public Request(CalculationDate calculationDate, decimal baseTax, BankruptcyTaxRecord bankruptcyTaxRecord)
            {
                CalculationDate = calculationDate;
                BaseTax = baseTax;
                BankruptcyTaxRecord = bankruptcyTaxRecord;
            }

            public CalculationDate CalculationDate { get; }
            public decimal BaseTax { get; }
            public TractTaxRecord TractTaxRecord { get; }
            public BankruptcyTaxRecord BankruptcyTaxRecord { get; }
        }
    }
}