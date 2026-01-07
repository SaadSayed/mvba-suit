using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetActiveWorkingSet : RequestHandler<SetActiveWorkingSet.Request, WorkingSetListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetActiveWorkingSet(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetListModel Set([NotNull] WorkingSet workingSet)
        {
            var alert = _mediator.Send(new SetWorkingSetAsActive.Request(workingSet)).Result;
            if (!alert.IsSuccess())
            {
                return new WorkingSetListModel
                {
                    Alert = alert
                };
            }

            var workingSetListModel = _mediator.Send(new GetWorkingSetsForUserAngular.Request()).Result;
            workingSetListModel.DefaultWorkingSet.SelectedId = workingSet.Id;
            workingSetListModel.Items.ForEach(x => x.Current = x.Id == workingSet.Id);
            workingSetListModel.Alert = Alert.Success($"{workingSet.DisplayName} is set to active working set.");
            return workingSetListModel;
        }

        protected override WorkingSetListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetListModel
                {
                    Alert = alert
                };
            }

            var workingSet = _mediator.GetWorkingSet(request.DefaultWorkingSetId); // checked

            return Set(workingSet);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetListModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string DefaultWorkingSetId { get; set; } = "";
        }
    }
}