using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPenaltyAndInterestRateReactModel : RequestHandler<ConvertToPenaltyAndInterestRateReactModel.Request, PenaltyAndInterestRateReactModel>
    {
        private static PenaltyAndInterestRateReactModel Convert(PenaltyAndInterestRate penaltyAndInterestRate)
        {
            var model = penaltyAndInterestRate.MapTo<PenaltyAndInterestRateReactModel>();
            model.Id = penaltyAndInterestRate.Id.ToString();
            model.Name = penaltyAndInterestRate.Name;
            model.EffectiveTaxYear = penaltyAndInterestRate.EffectiveTaxYear.ToString();
            model.PenaltyMonthlyRate = penaltyAndInterestRate.PenaltyMonthlyRate.ToString();
            model.PenaltyMaxRate = penaltyAndInterestRate.PenaltyMaxRate.ToString();
            model.PenaltyRateOffset = penaltyAndInterestRate.PenaltyRateOffset.ToString();
            model.InterestCalcType = new KeyAndDescriptionReactModel(penaltyAndInterestRate.InterestCalcType);
            model.OldInterestMonthlyRate = penaltyAndInterestRate.OldInterestMonthlyRate.ToString();
            model.NewInterestMonthlyRate = penaltyAndInterestRate.NewInterestMonthlyRate.ToString();
            model.CalculateFees = penaltyAndInterestRate.CalculateFees;

            return model;
        }

        protected override PenaltyAndInterestRateReactModel Handle(Request request)
        {
            return Convert(request.PenaltyAndInterestRate);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<PenaltyAndInterestRateReactModel>
        {
            public Request([NotNull] PenaltyAndInterestRate entity)
            {
                PenaltyAndInterestRate = entity;
            }

            [NotNull]
            public PenaltyAndInterestRate PenaltyAndInterestRate { get; }
        }
    }
}