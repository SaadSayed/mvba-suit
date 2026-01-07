using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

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
    public sealed class CreateEntityReact : RequestHandler<CreateEntityReact.Request, ReactResponseModel<EntityReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateEntityReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<EntityReactModel> Save(IHavePopulateEntityFieldsReact request)
        {
            var entities = _mediator.GetAllEntitiesOrderedByContractLongName();
            var entity = entities.Where(x=>x.IsActive).FirstOrDefault(x=>x.EntityCode == request.EntityCode);
            if (!(entity is null))
            {
                return new ReactResponseModel<EntityReactModel>(null, Notification.ErrorFor("Entity "+entity.ContractLongName+" already has code " + request.EntityCode + ".").ToAlert());
            }

            entity = new Entity();
            var populateAlert = _mediator.Send(new PopulateEntityReact.Request(request, entity)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<EntityReactModel>(null, populateAlert);
            }

            var allEntities = _mediator.GetAllEntitiesOrderedByContractLongName();
            if (allEntities.Any(x => x.Key == entity.Key))
            {
                return new ReactResponseModel<EntityReactModel>(null, Notification.ErrorFor("There is already an Entity with this Name.").ToAlert());
            }

            entity.IsActive = true;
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
            return Save(request);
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
            [TsNotNull]
            public string JurisdictionKey { get; set; } = "";
            [TsNull]
            public string ProcessingSequence { get; set; }
        }
    }

    public interface IHavePopulateEntityFieldsReact : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string ContractLongName { get; }
        [CanBeNull, ValidationType(typeof(ContractStatus))]
        string ContractStatusKey { get; }
        [NotNull, ValidationRequireNonEmpty]
        string EntityCode { get; }
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        string JurisdictionKey { get; }
        [CanBeNull, ValidationType(FieldValidationType.Digits)]
        string ProcessingSequence { get; }
    }

}