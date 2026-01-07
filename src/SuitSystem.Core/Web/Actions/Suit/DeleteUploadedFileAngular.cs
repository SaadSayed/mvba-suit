using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;
using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteUploadedFileAngular : RequestHandler<DeleteUploadedFileAngular.Request, Alert>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private readonly IMediator _mediator;

        private readonly IRepository _repository;
        private readonly ISaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteUploadedFileAngular(
            IRepository repository,
            ISaveService saveService,
            ISystemService systemService,
            IMediator mediator)
        {
            _repository = repository;
            _saveService = saveService;
            _systemService = systemService;
            _mediator = mediator;
        }

        private Alert Delete(Request request)
        {
            if (!int.TryParse(request.Id, out var intId))
            {
                return Alert.GetInvalidIdAlert(request.Id);
            }
            var successFileNames = new List<string>();
            var errorFileNames = new List<string>();
            foreach (var fileName in request.Files)
            {
                if (fileName.Contains("."))
                {
                    var parts = fileName.Split('.');
                    if (parts.Length < 3)
                    {
                        return Alert.Failure("'"+fileName+"' is an invalid file name.", statusCode:422);
                    }
                    var fileDetails = parts[2];
                    var result = DeleteFile(fileName, request.EntityType, intId);
                    if (!result.IsSuccess())
                    {
                        return result;
                    }
                    successFileNames.Add(fileDetails);
                }
                else
                {
                    errorFileNames.Add(fileName);
                }
            }

            return errorFileNames.Any()
                ? Alert.Failure($"{FileNotExistsErrorMessage}: {errorFileNames.CombineAsEnglishSentence()}")
                : successFileNames.Count == 1
                    ? Alert.Success($"{successFileNames.CombineAsEnglishSentence()} was successfully deleted")
                    : Alert.Success($"{successFileNames.CombineAsEnglishSentence()} were successfully deleted");
        }

        private Alert DeleteFile(string fullFileDetails, string fileUploadCaseType, int id)
        {
            var fileDetails = fullFileDetails.Split('.');
            var controlNumber = fileDetails[0];
            var fileUploadFor = FileUploadCaseType.GetFor(fileUploadCaseType).OrDefault();
            if (fileUploadFor.GetFileNameDetailsByControlNumber is null)
            {
                return Alert.Failure("'" + fileUploadCaseType + "' is an invalid FileUploadCaseType.", 422);
            }
            var fileNameDetails = fileUploadFor.GetFileNameDetailsByControlNumber(_mediator, controlNumber);
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (fileNameDetails is null)
            {
                return Alert.Failure("'" + fullFileDetails + "' is an invalid file name.", 422);
            }
            var directoryStructure = _mediator.Send(new GetDirectoryStructureForFile.Request(fileNameDetails.Id, fileNameDetails.CreateDate)).Result;
            using (new AppPoolUserImpersonator())
            {
                var filePath = Path.Combine(_mediator.Send(new GetStorageDirectory.Request(fileUploadFor.BaseDirectoryKey, directoryStructure)).Result, fullFileDetails);

                _mediator.Send(new DeleteFile.Request(filePath)).Wait();
            }

            fileUploadFor.SaveFileDeleteCaseEvent(_repository, _saveService, _systemService, _mediator, id, fullFileDetails);
            return Alert.Success("");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Delete(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Files { get; set; } = new List<string>();
            [TsNull, CanBeNull, ValidationType(typeof(FileUploadCaseType))]
            public string EntityType { get; set; } = "";
            public string Id { get; set; }
        }
    }
}