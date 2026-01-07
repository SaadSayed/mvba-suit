using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateHold : RequestHandler<CreateHold.Request, ReactResponseModel<HoldModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateHold(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<HoldModel> Save(IHavePopulateHoldFields request)
        {
            var hold = new Hold();

            var populateAlert = _mediator.Send(new PopulateHold.Request(request, hold)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<HoldModel>(null, populateAlert);
            }
            var holdsIdsInDesiredOrder = _mediator.GetAllHolds(x => x.Priority).Select(x => x.Id.ToString()).ToList();
            _mediator.Send(new NormalizeHoldPriorities.Request(holdsIdsInDesiredOrder)).Wait();

            hold.Priority = 1 + holdsIdsInDesiredOrder.Count;
            hold.Key = Hold.CreateKey(hold.Name);

            var alert = _mediator.SaveToSqlServer(hold);
            alert = alert.BuildAlert<Hold>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<HoldModel>(null, alert);
            }

            ThreadExtensions.RemoveKey(nameof(HoldCache));

            var converted = _mediator.Send(new ConvertToHoldModel.Request(hold)).Result;
            return new ReactResponseModel<HoldModel>(converted, alert);
        }

        protected override ReactResponseModel<HoldModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<HoldModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<HoldModel>>, IHavePopulateHoldFields
        {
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