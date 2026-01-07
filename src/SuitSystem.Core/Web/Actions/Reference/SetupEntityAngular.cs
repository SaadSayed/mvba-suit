using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupEntityAngular : RequestHandler<SetupEntityAngular.Request, EntityAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupEntityAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        protected override EntityAngularModel Handle(Request request)
        {
            var entity = new Entity();
            var entityModel = _mediator.Send(new ConvertToEntityAngularModel.Request(entity)).Result;

            var validations = _validationService.For<Entity, EntityAngularModel>().GetValidations(entityModel);
            entityModel.Validation = new ValidationModel(validations);
            return entityModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityAngularModel>
        {
        }
    }
}