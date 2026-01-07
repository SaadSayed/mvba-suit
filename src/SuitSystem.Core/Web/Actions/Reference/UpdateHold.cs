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
    public sealed class UpdateHold : RequestHandler<UpdateHold.Request, ReactResponseModel<HoldModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateHold(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<HoldModel> Update(Hold hold, IHavePopulateHoldFields request)
        {
            var populateAlert = _mediator.Send(new PopulateHold.Request(request, hold)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<HoldModel>(null, populateAlert);
            }
            
            var alert = _mediator.SaveToSqlServer(hold);
            alert = alert.BuildAlert<Hold>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<HoldModel>(null, alert);
            }

            var converted = _mediator.Send(new ConvertToHoldModel.Request(hold)).Result;
            return new ReactResponseModel<HoldModel>(converted, alert);
        }

        protected override ReactResponseModel<HoldModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<HoldModel>(null, alert);
            }
            var hold = _mediator.GetHold(request.Id); // checked
            return Update(hold, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<HoldModel>>, IHavePopulateHoldFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string HoldCode { get; set; }
            public bool ReportingOnly { get; set; }
            [TsNull]
            public string Description { get; set; }
            public bool IsDataload { get; set; }
        }
    }
}