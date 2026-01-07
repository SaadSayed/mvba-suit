using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetPenaltyAndInterestRateReact : RequestHandler<GetPenaltyAndInterestRateReact.Request, ReactResponseModel<PenaltyAndInterestRateReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPenaltyAndInterestRateReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PenaltyAndInterestRateReactModel Get(PenaltyAndInterestRate penaltyAndInterestRate)
        {
            var penaltyAndInterestRateModel = _mediator.Send(new ConvertToPenaltyAndInterestRateReactModel.Request(penaltyAndInterestRate)).Result;
            return penaltyAndInterestRateModel;
        }

        protected override ReactResponseModel<PenaltyAndInterestRateReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<PenaltyAndInterestRateReactModel>
                {
                    Alert = alert
                };
            }

            var penaltyAndInterestRate = _mediator.GetPenaltyAndInterestRate(request.PenaltyAndInterestRateId); // checked

            return new ReactResponseModel<PenaltyAndInterestRateReactModel>(Get(penaltyAndInterestRate), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<PenaltyAndInterestRateReactModel>>
        {
            public Request([NotNull] string penaltyAndInterestRateId)
            {
                PenaltyAndInterestRateId = penaltyAndInterestRateId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(PenaltyAndInterestRate))]
            public string PenaltyAndInterestRateId { get; }
        }
    }
}