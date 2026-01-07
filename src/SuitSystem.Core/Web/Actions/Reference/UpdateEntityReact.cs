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
    public sealed class UpdateEntityReact : RequestHandler<UpdateEntityReact.Request, ReactResponseModel<EntityReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEntityReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<EntityReactModel> Update(Entity entity, Request request)
        {
            var populateAlert = _mediator.Send(new PopulateEntityReact.Request(request, entity)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<EntityReactModel>(null, populateAlert);
            }

            entity.IsActive = !request.Inactive;

            var notification = _mediator.SaveToSqlServer(entity);

            var alert = notification.BuildAlert<Entity>(Operation.Save);
            var model = _mediator.Send(new ConvertToEntityReactModel.Request(entity)).Result;
            return new ReactResponseModel<EntityReactModel>(model, alert);
        }

        protected override ReactResponseModel<EntityReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<EntityReactModel>(null, alert);
            }

            var entity = _mediator.GetEntity(request.Id); // checked

            return Update(entity, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<EntityReactModel>>, IHavePopulateEntityFieldsReact
        {
            [TsNotNull]
            public string ContractLongName { get; set; } = "";
            [TsNull]
            public string ContractStatusKey { get; set; }
            [TsNotNull]
            public string EntityCode { get; set; } = "";
            public bool Inactive { get; set; }
            [TsNotNull]
            public string JurisdictionKey { get; set; } = "";
            [TsNull]
            public string ProcessingSequence { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Entity), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
        }
    }
}