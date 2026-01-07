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
    public sealed class EditHold : RequestHandler<EditHold.Request, ReactResponseModel<HoldModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EditHold(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<HoldModel> Edit(Hold hold)
        {
            var holdModel = _mediator.Send(new ConvertToHoldModel.Request(hold)).Result;
            var response = new ReactResponseModel<HoldModel>(holdModel, Alert.Success(""));
            return response;
        }

        protected override ReactResponseModel<HoldModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<HoldModel>(null, alert);
            }
            var hold = _mediator.GetHold(request.Id); // checked
            return Edit(hold);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<HoldModel>>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeId)]
            public string Id { get; }
        }
    }
}