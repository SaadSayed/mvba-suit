using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupOfficeAngular : RequestHandler<SetupOfficeAngular.Request, OfficeAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupOfficeAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        protected override OfficeAngularModel Handle(Request request)
        {
            var office = new Office();
            var OfficeModel = _mediator.Send(new ConvertToOfficeAngularModel.Request(office)).Result;

            var validations = _validationService.For<Office, OfficeAngularModel>().GetValidations(OfficeModel);
            OfficeModel.Validation = new ValidationModel(validations);
            return OfficeModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<OfficeAngularModel>
        {
        }
    }
}