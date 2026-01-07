using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulatePenaltyAndInterestRate : RequestHandler<PopulatePenaltyAndInterestRate.Request, Alert>
    {
        private static Alert Populate(IHavePopulatePenaltyAndInterestRateFields source, PenaltyAndInterestRate penaltyAndInterestRate)
        {
            if (!source.IsValid<PenaltyAndInterestRate>(out var alert))
            {
                return alert;
            }

            penaltyAndInterestRate.EffectiveTaxYear = source.EffectiveTaxYear.GetYear();
            penaltyAndInterestRate.PenaltyMonthlyRate = source.PenaltyMonthlyRate.GetDecimal();
            penaltyAndInterestRate.PenaltyMaxRate = source.PenaltyMaxRate.GetDecimal();
            penaltyAndInterestRate.PenaltyRateOffset = source.PenaltyRateOffset.GetDecimal();
            penaltyAndInterestRate.InterestCalcType = InterestCalcType.GetFor(source.InterestCalcTypeKey);
            penaltyAndInterestRate.OldInterestMonthlyRate = source.OldInterestMonthlyRate.GetDecimal();
            penaltyAndInterestRate.NewInterestMonthlyRate = source.NewInterestMonthlyRate.GetDecimal();
            penaltyAndInterestRate.CalculateFees = source.CalculateFees;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.PenaltyAndInterestRate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulatePenaltyAndInterestRateFields source, PenaltyAndInterestRate penaltyAndInterestRate)
            {
                PenaltyAndInterestRate = penaltyAndInterestRate;
                Source = source;
            }

            public PenaltyAndInterestRate PenaltyAndInterestRate { get; }
            public IHavePopulatePenaltyAndInterestRateFields Source { get; }
        }
    }
}