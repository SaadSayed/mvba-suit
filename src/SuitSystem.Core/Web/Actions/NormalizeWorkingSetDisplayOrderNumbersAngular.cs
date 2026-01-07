using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class NormalizeWorkingSetDisplayOrderNumbersAngular : RequestHandler<NormalizeWorkingSetDisplayOrderNumbersAngular.Request, WorkingSetListModel>
    {
        private readonly IDisplayOrderService _displayOrderService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeWorkingSetDisplayOrderNumbersAngular(
            IMediator mediator,
            IDisplayOrderService displayOrderService)
        {
            _mediator = mediator;
            _displayOrderService = displayOrderService;
        }

        private WorkingSetListModel Normalize(List<int> ids)
        {
            var workingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().ToList();
            _displayOrderService.ReAssignDisplayOrder(ids, workingSets);

            var alert = Alert.Empty();
            foreach (var workingSet in workingSets)
            {
                alert = _mediator.SaveToSqlServer(workingSet);
                if (!alert.IsSuccess())
                {
                    break;
                }
            }

            var user = _mediator.CurrentUser();
            var workingSetListModel = _mediator.Send(new GetWorkingSetsForUserAngular.Request(user)).Result;
            workingSetListModel.Alert = alert.ToAlert("Successfully re-ordered the working sets");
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

            var ids = new List<int>();
            foreach (var id in request.SortOrder)
            {
                var workingSet = _mediator.GetWorkingSet(id); // checked
                ids.Add(workingSet.Id);
            }

            return Normalize(ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetListModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(WorkingSet)), ValidationFieldLabel("Working Set")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}