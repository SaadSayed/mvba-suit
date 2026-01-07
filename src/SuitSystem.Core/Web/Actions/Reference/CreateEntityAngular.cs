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
    public sealed class CreateEntityAngular : RequestHandler<CreateEntityAngular.Request, AngularResponseModel<EntityAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateEntityAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<EntityAngularModel> Save(IHavePopulateEntityFieldsAngular request)
        {
            var entities = _mediator.GetAllEntitiesOrderedByContractLongName();
            var entity = entities.Where(x=>x.IsActive).FirstOrDefault(x=>x.EntityCode == request.EntityCode);
            if (!(entity is null))
            {
                return new AngularResponseModel<EntityAngularModel>(null, Notification.ErrorFor("Entity "+entity.ContractLongName+" already has code " + request.EntityCode + ".").ToAlert());
            }

            entity = new Entity();
            var populateAlert = _mediator.Send(new PopulateEntityAngular.Request(request, entity)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<EntityAngularModel>(null, populateAlert);
            }

            var allEntities = _mediator.GetAllEntitiesOrderedByContractLongName();
            if (allEntities.Any(x => x.Key == entity.Key))
            {
                return new AngularResponseModel<EntityAngularModel>(null, Notification.ErrorFor("There is already an Entity with this Name.").ToAlert());
            }

            var notification = _mediator.SaveToSqlServer(entity);
            var alert = notification.BuildAlert<Entity>(Operation.Save);
            var model = _mediator.Send(new ConvertToEntityAngularModel.Request(entity)).Result;
            return new AngularResponseModel<EntityAngularModel>(model, alert);
        }

        protected override AngularResponseModel<EntityAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<EntityAngularModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<EntityAngularModel>>, IHavePopulateEntityFieldsAngular
        {
            [TsNotNull]
            public string ContractLongName { get; set; } = "";
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ContractStatus { get; set; }
            [TsNotNull]
            public string EntityCode { get; set; } = "";
            public bool IsActive { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public int? ProcessingSequence { get; set; }
        }
    }

    public interface IHavePopulateEntityFieldsAngular : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string ContractLongName { get; }
        [CanBeNull, ValidationType(typeof(ContractStatus))]
        DropDownListRequestModelHavingSelectedValueWithKey ContractStatus { get; }
        [NotNull, ValidationRequireNonEmpty]
        string EntityCode { get; }
        bool IsActive { get; }
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; }
        [CanBeNull]
        int? ProcessingSequence { get; }
    }
}