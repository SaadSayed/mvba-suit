using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPenaltyAndInterestRateAngularModel : RequestHandler<ConvertToPenaltyAndInterestRateAngularModel.Request, PenaltyAndInterestRateAngularModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ConvertToPenaltyAndInterestRateAngularModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        private PenaltyAndInterestRateAngularModel Convert(PenaltyAndInterestRate penaltyAndInterestRate)
        {
            var model = penaltyAndInterestRate.MapTo<PenaltyAndInterestRateAngularModel>();
            model.Id = penaltyAndInterestRate.Id.ToString();
            model.Name = penaltyAndInterestRate.Name;
            model.EffectiveTaxYear = penaltyAndInterestRate.EffectiveTaxYear;
            model.PenaltyMonthlyRate = penaltyAndInterestRate.PenaltyMonthlyRate.ToString();
            model.PenaltyMaxRate = penaltyAndInterestRate.PenaltyMaxRate.ToString();
            model.PenaltyRateOffset = penaltyAndInterestRate.PenaltyRateOffset.ToString();
            model.InterestCalcType = _mediator.Send(new GetInterestCalcTypesDropDownList.Request(penaltyAndInterestRate.InterestCalcType)).Result;
            model.OldInterestMonthlyRate = penaltyAndInterestRate.OldInterestMonthlyRate.ToString();
            model.NewInterestMonthlyRate = penaltyAndInterestRate.NewInterestMonthlyRate.ToString();
            model.CalculateFees = penaltyAndInterestRate.CalculateFees;

            return model;
        }

        protected override PenaltyAndInterestRateAngularModel Handle(Request request)
        {
            return Convert(request.PenaltyAndInterestRate);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<PenaltyAndInterestRateAngularModel>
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