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
    public sealed class GetEntityAngular : RequestHandler<GetEntityAngular.Request, EntityAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEntityAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private EntityAngularModel Edit(Entity entity)
        {
            var entityModel = _mediator.Send(new ConvertToEntityAngularModel.Request(entity)).Result;
            var validations = _validationService.For<Entity, EntityAngularModel>().GetValidations(entityModel);
            entityModel.Validation = new ValidationModel(validations);
            return entityModel;
        }

        protected override EntityAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EntityAngularModel
                {
                    Alert = alert
                };
            }

            var entity = _mediator.GetEntity(request.EntityId); // checked

            return Edit(entity);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityAngularModel>
        {
            public Request([NotNull] string entityId)
            {
                EntityId = entityId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Entity), FieldValidationType.DomainTypeId)]
            public string EntityId { get; }
        }
    }
}