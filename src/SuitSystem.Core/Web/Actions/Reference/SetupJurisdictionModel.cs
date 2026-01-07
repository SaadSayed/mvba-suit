using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupJurisdictionModel : RequestHandler<SetupJurisdictionModel.Request, JurisdictionAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupJurisdictionModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        protected override JurisdictionAngularModel Handle(Request request)
        {
            var jurisdiction = new Jurisdiction();
            var jurisdictionModel = _mediator.Send(new ConvertToJurisdictionAngularModel.Request(jurisdiction)).Result;

            var validations = _validationService.For<Jurisdiction, JurisdictionAngularModel>().GetValidations(jurisdictionModel);
            jurisdictionModel.Validation = new ValidationModel(validations);
            return jurisdictionModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionAngularModel>
        {
        }
    }
}