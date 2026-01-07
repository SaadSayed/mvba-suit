using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CalculateCurrentTotalDue : RequestHandler<CalculateCurrentTotalDue.Request, decimal>
    {
        private readonly IMediator _mediator;
        private readonly ITaxCalculator _taxCalculator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateCurrentTotalDue(
            ITaxCalculator taxCalculator,
            IMediator mediator)
        {
            _taxCalculator = taxCalculator;
            _mediator = mediator;
        }

        private decimal Calculate(RavenSuitCase @case, SubjurisdictionCache subjurisdictionCache)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            var totalDue = @case.GetActiveTracts()
                .SelectMany(x => x.PropertyAccounts)
                .Where(x => !x.Inactive)
                .Sum(x => GetCurrentTotalDue(x, !(@case.DateFiled is null), currentTaxCalculationDate, subjurisdictionCache));
            return totalDue;
        }

        private decimal Calculate(RavenBankruptcyCase @case, SubjurisdictionCache subjurisdictionCache)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            var totalDue = @case.GetActiveTracts()
                .SelectMany(x => x.PropertyAccounts)
                .Where(x => !x.Inactive)
                .Sum(x => GetCurrentTotalDue(x, @case.DateFiled, currentTaxCalculationDate, subjurisdictionCache));
            return totalDue;
        }

        private decimal Calculate(RavenBankruptcyTaxRecord taxRecord, Subjurisdiction subjurisdiction, DateTime? bankruptcyFiledDate, CalculationDate calculationDate, PropertyAccountType propertyType)
        {
            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(taxRecord, subjurisdiction, bankruptcyFiledDate, calculationDate, propertyType)).Result;
            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(subjurisdiction, calculationDate, taxRecord.TaxYear)).Result;
            var calculationResult = _taxCalculator.Calculate(taxRecordDto, rateSchedule);
            return calculationResult.TotalDue;
        }

        private decimal Calculate(RavenSuitTractTaxRecord taxRecord, Jurisdiction jurisdiction, Subjurisdiction subjurisdiction, bool includeSuitFees, CalculationDate calculationDate, PropertyAccountType propertyType)
        {
            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(taxRecord, jurisdiction, subjurisdiction, includeSuitFees, calculationDate, propertyType)).Result;
            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(subjurisdiction, calculationDate, taxRecord.TaxYear)).Result;
            var calculationResult = _taxCalculator.Calculate(taxRecordDto, rateSchedule);
            return calculationResult.TotalDue;
        }

        private decimal GetCurrentTotalDue(RavenBankruptcyTractPropertyAccount propertyAccount, DateTime? bankruptcyFiledDate, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdictionsKeys = propertyAccount.BankruptcyTaxRecords.Select(x => x.SubjurisdictionKey).ToArray();
            if (!subjurisdictionsKeys.Any())
            {
                return 0;
            }

            var totalDue = propertyAccount.BankruptcyTaxRecords
                .Select(x =>
                {
                    var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
                    return subjurisdiction is null ? 0 : Calculate(x, subjurisdiction, bankruptcyFiledDate, calculationDate, PropertyAccountType.GetFor(propertyAccount.AccountType));
                })
                .Sum(x => x);
            return totalDue;
        }

        private decimal GetCurrentTotalDue(RavenSuitTractPropertyAccount propertyAccount, bool includeSuitFees, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdictionsKeys = propertyAccount.TaxRecords.Select(x => x.SubjurisdictionKey).ToArray();
            if (!subjurisdictionsKeys.Any())
            {
                return 0;
            }

            var totalDue = propertyAccount.TaxRecords
                .Select(x =>
                {
                    var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
                    return subjurisdiction is null ? 0 : Calculate(x, subjurisdiction.Jurisdiction, subjurisdiction, includeSuitFees, calculationDate, propertyAccount.AccountType);
                })
                .Sum(x => x);
            return totalDue;
        }

        protected override decimal Handle(Request request)
        {
            if (request.HaveSuitCase)
            {
                return Calculate(request.SuitCase, request.SubjurisdictionCache);
            }

            return Calculate(request.BankruptcyCase, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<decimal>
        {
            public Request(RavenSuitCase suitCase, SubjurisdictionCache subjurisdictionCache)
            {
                SuitCase = suitCase;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public Request(RavenBankruptcyCase bankruptcyCase, SubjurisdictionCache subjurisdictionCache)
            {
                BankruptcyCase = bankruptcyCase;
                SubjurisdictionCache = subjurisdictionCache;
            }

            [CanBeNull]
            public RavenBankruptcyCase BankruptcyCase { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
            [CanBeNull]
            public RavenSuitCase SuitCase { get; }

            public bool HaveSuitCase => !(SuitCase is null);
            public bool HaveBankruptcyCase => !(BankruptcyCase is null);
        }
    }
}