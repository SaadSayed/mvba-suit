using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreatePenaltyAndInterestRateReact : RequestHandler<CreatePenaltyAndInterestRateReact.Request, ReactResponseModel<PenaltyAndInterestRateReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreatePenaltyAndInterestRateReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<PenaltyAndInterestRateReactModel> Save(Request request)
        {
            var penaltyAndInterestRate = new PenaltyAndInterestRate
            {
                Name = request.Name
            };

            var populateAlert = _mediator.Send(new PopulatePenaltyAndInterestRate.Request(request, penaltyAndInterestRate)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<PenaltyAndInterestRateReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(penaltyAndInterestRate);
            var alert = notification.BuildAlert<PenaltyAndInterestRate>(Operation.Save);
            var model = _mediator.Send(new ConvertToPenaltyAndInterestRateReactModel.Request(penaltyAndInterestRate)).Result;
            return new ReactResponseModel<PenaltyAndInterestRateReactModel>(model, alert);
        }
        
        protected override ReactResponseModel<PenaltyAndInterestRateReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<PenaltyAndInterestRateReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<PenaltyAndInterestRateReactModel>>, IHavePopulatePenaltyAndInterestRateFields
        {
            [TsNotNull]
            public string EffectiveTaxYear { get; set; } = "";
            [TsNotNull]
            public string PenaltyMaxRate { get; set; } = "";
            [TsNotNull]
            public string PenaltyMonthlyRate { get; set; } = "";
            [TsNotNull]
            public string PenaltyRateOffset { get; set; } = "";
            [TsNotNull]
            public string OldInterestMonthlyRate { get; set; } = "";
            [TsNotNull]
            public string NewInterestMonthlyRate { get; set; } = "";
            [TsNotNull]
            [NotNull, ValidationRequireNonEmpty]
            public string Name { get; set; } = "";
            [TsNotNull]
            public string InterestCalcTypeKey { get; set; } = "";
            public bool CalculateFees { get; set; }
        }
    }
}