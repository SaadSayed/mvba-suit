using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetPenaltyAndInterestRateAngular : RequestHandler<GetPenaltyAndInterestRateAngular.Request, PenaltyAndInterestRateAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPenaltyAndInterestRateAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private PenaltyAndInterestRateAngularModel Edit(PenaltyAndInterestRate penaltyAndInterestRate)
        {
            var penaltyAndInterestRateModel = _mediator.Send(new ConvertToPenaltyAndInterestRateAngularModel.Request(penaltyAndInterestRate)).Result;
            var validations = _validationService.For<PenaltyAndInterestRate, PenaltyAndInterestRateAngularModel>().GetValidations(penaltyAndInterestRateModel);
            penaltyAndInterestRateModel.Validation = new ValidationModel(validations);
            return penaltyAndInterestRateModel;
        }

        protected override PenaltyAndInterestRateAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PenaltyAndInterestRateAngularModel
                {
                    Alert = alert
                };
            }

            var penaltyAndInterestRate = _mediator.GetPenaltyAndInterestRate(request.PenaltyAndInterestRateId); // checked

            return Edit(penaltyAndInterestRate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PenaltyAndInterestRateAngularModel>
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