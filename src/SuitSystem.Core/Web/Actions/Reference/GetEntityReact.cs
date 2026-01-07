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
    public sealed class GetEntityReact : RequestHandler<GetEntityReact.Request, ReactResponseModel<EntityReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEntityReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EntityReactModel Get(Entity entity)
        {
            var entityModel = _mediator.Send(new ConvertToEntityReactModel.Request(entity)).Result;
            return entityModel;
        }

        protected override ReactResponseModel<EntityReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<EntityReactModel>
                {
                    Alert = alert
                };
            }

            var entity = _mediator.GetEntity(request.EntityId); // checked

            return new ReactResponseModel<EntityReactModel>(Get(entity), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<EntityReactModel>>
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