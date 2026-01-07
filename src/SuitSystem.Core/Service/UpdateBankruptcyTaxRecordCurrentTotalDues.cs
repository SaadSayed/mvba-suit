using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyTaxRecordCurrentTotalDues : RequestHandler<UpdateBankruptcyTaxRecordCurrentTotalDues.Request>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateBankruptcyTaxRecordCurrentTotalDues(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void UpdateCurrentTotalDue(BankruptcyCase bankruptcyCase, CalculationDate calculationDate)
        {
            bankruptcyCase.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).ForEach(x => UpdateCurrentTotalDue(x, calculationDate));
        }

        private void UpdateCurrentTotalDue(BankruptcyPropertyAccount propertyAccount, CalculationDate calculationDate)
        {
// ReSharper disable once PossibleInvalidOperationException
            var bankruptcyFileDate = propertyAccount.BankruptcyTract.BankruptcyCase.DateFiled.Value;

            SetCurrentTotalDue(propertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear <= bankruptcyFileDate.Year), new CalculationDate(month:bankruptcyFileDate.Month, year:bankruptcyFileDate.Year));
            SetCurrentTotalDue(propertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear > bankruptcyFileDate.Year), calculationDate);
        }

        private void UpdateCurrentTotalDue(BankruptcyTract tract, CalculationDate calculationDate)
        {
            tract.BankruptcyPropertyAccounts.ForEach(x => UpdateCurrentTotalDue(x, calculationDate));
        }

        private void SetCurrentTotalDue(IEnumerable<BankruptcyTaxRecord> bankruptcyTaxRecords, CalculationDate calculationDate)
        {
            var nextMonth = calculationDate.NextMonth;

            bankruptcyTaxRecords.ForEach(x =>
            {
                var calculatedValues = _mediator.Send(new ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel.Request(x, calculationDate)).Result;
                var nextCalculatedValues = _mediator.Send(new ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel.Request(x, nextMonth)).Result;
                x.PenaltyDue = calculatedValues.PenaltyDue;
                x.InterestDue = calculatedValues.InterestDue;
                x.CurrentTotalDue = calculatedValues.TotalDue;
                x.NextTotalDue = nextCalculatedValues.TotalDue;
                x.DueDate = calculationDate.Date;

                if (calculatedValues.FeeSource == FeeType.SuitFee || calculatedValues.FeeSource == FeeType.BankruptcyCollectionFee)
                {
                    x.SuitFee = calculatedValues.FeeDue;
                }
                else
                {
                    x.CollectionFee = calculatedValues.FeeDue;
                }
            });
        }

        protected override void Handle(Request request)
        {
            var calculationDate = request.CalculationDate ?? _mediator.CurrentTaxCalculationDate();
            if (!(request.BankruptcyCase is null))
            {
                UpdateCurrentTotalDue(request.BankruptcyCase, calculationDate);
            }
            else if (!(request.Tract is null))
            {
                UpdateCurrentTotalDue(request.Tract, calculationDate);
            }
            else if (!(request.PropertyAccount is null))
            {
                UpdateCurrentTotalDue(request.PropertyAccount, calculationDate);
            }
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(BankruptcyCase bankruptcyCase, CalculationDate calculationDate = null)
            {
                BankruptcyCase = bankruptcyCase;
                CalculationDate = calculationDate;
            }

            public Request(BankruptcyTract tract, CalculationDate calculationDate = null)
            {
                Tract = tract;
                CalculationDate = calculationDate;
            }

            public Request([NotNull] BankruptcyPropertyAccount propertyAccount, CalculationDate calculationDate = null)
            {
                PropertyAccount = propertyAccount;
                CalculationDate = calculationDate;
            }

            public BankruptcyTract Tract { get; }
            public BankruptcyCase BankruptcyCase { get; }
            public BankruptcyPropertyAccount PropertyAccount { get; }
            public CalculationDate CalculationDate { get; }
        }
    }
}