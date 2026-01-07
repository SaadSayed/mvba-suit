using System;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UploadWorkOrderFileReact : RequestHandler<UploadWorkOrderFileReact.Request, ReactResponseModel<WorkOrderFileListItemModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public UploadWorkOrderFileReact(
            IMediator mediator,
            IRavenDbSaveService saveService,
            ISystemService systemService)
        {
            _mediator = mediator;
            _saveService = saveService;
            _systemService = systemService;
        }

        private ReactResponseModel<WorkOrderFileListItemModel> UploadFile(string fileDescription, RavenWorkOrder workOrder, bool isPublic, IHttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
        {
            var fileDetail = new FileDetail();
            if (httpPostedFileBaseWrapper?.HavePostedFile == true)
            {
                fileDetail.name = httpPostedFileBaseWrapper.FileName;
                fileDetail.size = httpPostedFileBaseWrapper.ContentLength;
                fileDetail.type = httpPostedFileBaseWrapper.ContentType;
            }

            var fileUploadDetails = new[]
            {
                fileDetail.name, fileDescription
            };

            // ReSharper disable once PossibleNullReferenceException
            var originalFileNameWithoutExtension = Path.GetFileNameWithoutExtension(httpPostedFileBaseWrapper.FileName); // checked not null
            if (string.IsNullOrEmpty(originalFileNameWithoutExtension))
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>(null, Alert.Failure("Error uploading the file. Could not retrieve the file name."));
            }

            var fileExtension = Path.GetExtension(httpPostedFileBaseWrapper.FileName);

            var hash = httpPostedFileBaseWrapper.Bytes.GetHashForUseInFileName();
            var originalFileWithoutDots = originalFileNameWithoutExtension.Replace(".", " ");
            var currentDate = _systemService.CurrentDateTime;
            workOrder.WorkOrderFileCount++;
            var workOrderFile = new WorkOrderFile
            {
                FileId = $"{workOrder.Number}_{workOrder.WorkOrderFileCount}",
                CreateDate = currentDate,
                CreatedBy = _mediator.CurrentUser().LoginName,
                IsPublic = isPublic,
                FileName = $"{originalFileWithoutDots}{fileExtension}",
                Description = fileUploadDetails[1]
            };
            if (workOrder.Files is null)
            {
                workOrder.Files = new List<WorkOrderFile>();
            }

            workOrder.Files.Add(workOrderFile);
            _saveService.Save(workOrder);
            _mediator.Send(new SaveEntityFile.Request(httpPostedFileBaseWrapper, Core.Constants.FilePaths.UploadWorkOrderDocumentsDirectory, workOrder.Number, workOrderFile.FileId, hash, originalFileWithoutDots, fileExtension)).Wait();

            var userCache = _mediator.CreateUserCache();

            var result = _mediator.Send(new ConvertToWorkOrderFileListItemModel.Request(workOrderFile, userCache, workOrder)).Result;

            return new ReactResponseModel<WorkOrderFileListItemModel>(result, Alert.Success("Successfully uploaded the file"));
        }

        public static string GetWorkOrderEntityId(string workOrderNumber)
        {
            var workOrderNumberSplits = workOrderNumber.Split('_');
            return workOrderNumberSplits[1].Length > 1 ? workOrderNumberSplits[1] : workOrderNumber;
        }

        protected override ReactResponseModel<WorkOrderFileListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>(null, alert);
            }
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.WorkOrderNumber); // checked
            if (request.File.HavePostedFile)
            {
                if (request.File.FileName.IsNullOrEmpty(true))
                {
                    return new ReactResponseModel<WorkOrderFileListItemModel>(null, Alert.Failure("Error uploading the file. Please select a file."));
                }
            }

            if (request.File.FileName is null)
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>(null, Alert.Failure("Error uploading the file. Could not retrieve the file name."));
            }

            if (request.File.ContentLength <= 0)
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>(null, Alert.Failure("Error uploading the file."));
            }
            return UploadFile(request.FileDescription, workOrder, request.IsPublic, request.File);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderFileListItemModel>>
        {
            public Request(string fileDescription, string workOrderNumber, bool isPublic, HttpPostedFileBaseWrapper file)
            {
                File = file;
                FileDescription = fileDescription;
                WorkOrderNumber = workOrderNumber;
                IsPublic = isPublic;
            }

            public bool IsPublic { get; }

            [TsNotNull, NotNull]
            public IHttpPostedFileBaseWrapper File { get; }
            [TsNotNull, NotNull]
            public string FileDescription { get; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.WorkOrder)]
            public string WorkOrderNumber { get; }
        }
    }
}