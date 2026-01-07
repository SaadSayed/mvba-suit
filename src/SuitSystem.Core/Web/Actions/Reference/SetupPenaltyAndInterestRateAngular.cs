using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupPenaltyAndInterestRateAngular : RequestHandler<SetupPenaltyAndInterestRateAngular.Request, PenaltyAndInterestRateAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupPenaltyAndInterestRateAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        protected override PenaltyAndInterestRateAngularModel Handle(Request request)
        {
            var penaltyAndInterestRate = new PenaltyAndInterestRate();
            var penaltyAndInterestRateModel = _mediator.Send(new ConvertToPenaltyAndInterestRateAngularModel.Request(penaltyAndInterestRate)).Result;

            var validations = _validationService.For<PenaltyAndInterestRate, PenaltyAndInterestRateAngularModel>().GetValidations(penaltyAndInterestRateModel);
            penaltyAndInterestRateModel.Validation = new ValidationModel(validations);
            return penaltyAndInterestRateModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PenaltyAndInterestRateAngularModel>
        {
        }
    }
}