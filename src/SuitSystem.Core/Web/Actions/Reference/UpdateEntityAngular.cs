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
    public sealed class UpdateEntityAngular : RequestHandler<UpdateEntityAngular.Request, AngularResponseModel<EntityAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEntityAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<EntityAngularModel> Update(Entity entity, IHavePopulateEntityFieldsAngular request)
        {
            var populateAlert = _mediator.Send(new PopulateEntityAngular.Request(request, entity)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<EntityAngularModel>(null, populateAlert);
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

            var entity = _mediator.GetEntity(request.Id); // checked

            return Update(entity, request);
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
            // ReSharper disable once AssignNullToNotNullAttribute
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; } = null;
            public int? ProcessingSequence { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Entity), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
        }
    }
}