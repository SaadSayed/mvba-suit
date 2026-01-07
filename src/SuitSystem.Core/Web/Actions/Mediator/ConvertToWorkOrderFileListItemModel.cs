using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToWorkOrderFileListItemModel : RequestHandler<ConvertToWorkOrderFileListItemModel.Request, WorkOrderFileListItemModel>
    {
        private WorkOrderFileListItemModel Convert(WorkOrderFile workOrderFile, UserCache userCache, RavenWorkOrder workOrder)
        {
            var createdBy = userCache.Get(workOrderFile.CreatedBy);
            var updatedBy = userCache.TryGet(workOrderFile.UpdatedBy);
            var model = new WorkOrderFileListItemModel
            {
                FileId = workOrderFile.FileId,
                // ReSharper disable once AssignNullToNotNullAttribute
                FileName = workOrderFile.FileName,
                FileDescription = workOrderFile.Description,
                IsPublic = workOrderFile.IsPublic,
                CreateDate = workOrderFile.CreateDate.ToIso8601String(),
                CreatedBy = new KeyAndDescriptionReactModel(createdBy),
                WorkOrderNumber = workOrder.Number
            };
            if (workOrderFile.UpdateDate.HasValue)
            {
                model.UpdateDate = workOrderFile.UpdateDate.Value.ToIso8601String();
                model.UpdatedBy = new KeyAndDescriptionReactModel(updatedBy);
            }

            return model;
        }

        protected override WorkOrderFileListItemModel Handle(Request request)
        {
            return Convert(request.WorkOrderFile, request.UserCache, request.WorkOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkOrderFileListItemModel>
        {
            public Request(WorkOrderFile workOrderFile, UserCache userCache, RavenWorkOrder workOrder)
            {
                WorkOrderFile = workOrderFile;
                UserCache = userCache;
                WorkOrder = workOrder;
            }

            public WorkOrderFile WorkOrderFile { get; }
            public UserCache UserCache { get; }
            public RavenWorkOrder WorkOrder { get; }
        }
    }
}