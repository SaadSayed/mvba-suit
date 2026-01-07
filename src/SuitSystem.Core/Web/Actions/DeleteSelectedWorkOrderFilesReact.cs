using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteSelectedWorkOrderFilesReact : RequestHandler<DeleteSelectedWorkOrderFilesReact.Request, Alert>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private readonly IMediator _mediator;

        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedWorkOrderFilesReact(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert Delete(RavenWorkOrder workOrder, IList<string> requestFileIds)
        {
            var successFileNames = new List<string>();
            var errorFileNames = new List<string>();

            var entityFileModels = workOrder.Files?.ToList() ?? new List<WorkOrderFile>();

            foreach (var requestFileId in requestFileIds)
            {
                var match = entityFileModels.FirstOrDefault(x => x.FileId == requestFileId);
                if (match is null)
                {
                    errorFileNames.Add(requestFileId);
                    continue;
                }
                DeleteFile(workOrder.Number, match.FileName);
                // ReSharper disable once AssignNullToNotNullAttribute
                var workOrderFileMatch = workOrder.Files.First(x => x.FileId == match.FileId);
                workOrder.Files.Remove(workOrderFileMatch);
                successFileNames.Add(match.FileName);
            }

            _ravenDbSaveService.Save(workOrder);
            return errorFileNames.Any()
                ? Alert.Failure($"{FileNotExistsErrorMessage}: {errorFileNames.CombineAsEnglishSentence()}")
                : successFileNames.Count == 1
                    ? Alert.Success($"{successFileNames.CombineAsEnglishSentence()} file was successfully deleted")
                    : Alert.Success($"{successFileNames.CombineAsEnglishSentence()} files were successfully deleted");
        }

        private void DeleteFile(string wordOrderNumber, string fileName)
        {
            using (new AppPoolUserImpersonator())
            {
                var structure = _mediator.Send(new GetDirectoryStructureForFile.Request(wordOrderNumber)).Result;
                var fileDir = _mediator.Send(new GetStorageDirectory.Request(Core.Constants.FilePaths.UploadWorkOrderDocumentsDirectory, structure)).Result;
                var filePath = Path.Combine(fileDir, wordOrderNumber, fileName);

                _mediator.Send(new DeleteFile.Request(filePath)).Wait();
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.WorkOrderNumber); // checked
            return Delete(workOrder, request.Keys);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("File")]
            public IList<string> Keys { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.WorkOrder)]
            public string WorkOrderNumber { get; set; } = "";
        }
    }
}