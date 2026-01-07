using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class SetCurrentTotalDue : RequestHandler<SetCurrentTotalDue.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetCurrentTotalDue(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Set(TractPropertyAccount tractPropertyAccount, bool includeSuitFees)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            Set(tractPropertyAccount, includeSuitFees, currentTaxCalculationDate, tractPropertyAccount.Tract.Case.JudgmentDate);
        }

        private void Set(TractPropertyAccount tractPropertyAccount, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate)
        {
            Set(tractPropertyAccount.TractTaxRecords, includeSuitFees, calculationDate, judgmentDate);
        }

        private void Set(Tract tract, bool includeSuitFees)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            TractPropertyAccountFilter.Active.GetFrom(tract).ForEach(x => Set(x, includeSuitFees, currentTaxCalculationDate, tract.Case.JudgmentDate));
        }

        private void Set(IEnumerable<IConvertibleToTaxRecordDto> tractTaxRecords, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate)
        {
            var nextCalculationDate = calculationDate.NextMonth;
            var thirdCalculationDate = nextCalculationDate.NextMonth;
            var fourthCalculationDate = thirdCalculationDate.NextMonth;
            tractTaxRecords.ForEach(x =>
            {
                var calculatedValues = _mediator.Send(new CalculateTaxes.Request(x, includeSuitFees, calculationDate, judgmentDate)).Result;
                var nextCalculatedValues = _mediator.Send(new CalculateTaxes.Request(x, includeSuitFees, nextCalculationDate, judgmentDate)).Result;
                var thirdCalculatedValues = _mediator.Send(new CalculateTaxes.Request(x, includeSuitFees, thirdCalculationDate, judgmentDate)).Result;
                var fourthCalculatedValues = _mediator.Send(new CalculateTaxes.Request(x, includeSuitFees, fourthCalculationDate, judgmentDate)).Result;
                x.CalculatedAmounts.CurrentMonth.PenaltyDue = calculatedValues.PenaltyDue;
                x.CalculatedAmounts.CurrentMonth.InterestDue = calculatedValues.InterestDue;
                x.CalculatedAmounts.CurrentMonth.TotalDue = calculatedValues.TotalDue;
                x.CalculatedAmounts.NextMonth.PenaltyDue = nextCalculatedValues.PenaltyDue;
                x.CalculatedAmounts.NextMonth.InterestDue = nextCalculatedValues.InterestDue;
                x.CalculatedAmounts.NextMonth.TotalDue = nextCalculatedValues.TotalDue;
                x.CalculatedAmounts.ThirdMonth.PenaltyDue = thirdCalculatedValues.PenaltyDue;
                x.CalculatedAmounts.ThirdMonth.InterestDue = thirdCalculatedValues.InterestDue;
                x.CalculatedAmounts.ThirdMonth.TotalDue = thirdCalculatedValues.TotalDue;
                x.CalculatedAmounts.FourthMonth.PenaltyDue = fourthCalculatedValues.PenaltyDue;
                x.CalculatedAmounts.FourthMonth.InterestDue = fourthCalculatedValues.InterestDue;
                x.CalculatedAmounts.FourthMonth.TotalDue = fourthCalculatedValues.TotalDue;
                x.CalculatedAmounts.DueDate = calculationDate.Date;
                if (calculatedValues.FeeSource == FeeType.SuitFee)
                {
                    x.CalculatedAmounts.CurrentMonth.SuitFee = calculatedValues.FeeDue;
                    x.CalculatedAmounts.NextMonth.SuitFee = nextCalculatedValues.FeeDue;
                    x.CalculatedAmounts.ThirdMonth.SuitFee = thirdCalculatedValues.FeeDue;
                    x.CalculatedAmounts.FourthMonth.SuitFee = fourthCalculatedValues.FeeDue;
                }
                else
                {
                    x.CalculatedAmounts.CurrentMonth.CollectionFee = calculatedValues.FeeDue;
                    x.CalculatedAmounts.NextMonth.CollectionFee = nextCalculatedValues.FeeDue;
                    x.CalculatedAmounts.ThirdMonth.CollectionFee = thirdCalculatedValues.FeeDue;
                    x.CalculatedAmounts.FourthMonth.CollectionFee = fourthCalculatedValues.FeeDue;
                }
            });
        }

        protected override void Handle(Request request)
        {
            if (request.HaveTract)
            {
                Set(request.Tract, request.IncludeSuitFees);
            }

            else if (request.HaveTractPropertyAccount)
            {
                if (!(request.CalculationDate is null))
                {
                    Set(request.TractPropertyAccount, request.IncludeSuitFees, request.CalculationDate, request.JudgmentDate);
                }
                else
                {
                    Set(request.TractPropertyAccount, request.IncludeSuitFees);
                }
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(TractPropertyAccount tractPropertyAccount, bool includeSuitFees)
            {
                TractPropertyAccount = tractPropertyAccount;
                IncludeSuitFees = includeSuitFees;
            }

            public Request(TractPropertyAccount tractPropertyAccount, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate)
            {
                TractPropertyAccount = tractPropertyAccount;
                IncludeSuitFees = includeSuitFees;
                CalculationDate = calculationDate;
                JudgmentDate = judgmentDate;
            }

            public Request(Tract tract, bool includeSuitFees)
            {
                Tract = tract;
                IncludeSuitFees = includeSuitFees;
            }

            public Tract Tract { get; }
            public TractPropertyAccount TractPropertyAccount { get; }
            public bool IncludeSuitFees { get; }
            public CalculationDate CalculationDate { get; }
            public DateTime? JudgmentDate { get; }

            public bool HaveTractPropertyAccount => !(TractPropertyAccount is null);

            public bool HaveTract => !(Tract is null);
        }
    }
}