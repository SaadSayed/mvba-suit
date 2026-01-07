using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteCommonDefendantFileAngular : RequestHandler<DeleteCommonDefendantFileAngular.Request, Alert>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCommonDefendantFileAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(string id, List<EntityFileModel> files)
        {
            var successFileNames = new List<string>();
            var errorFileNames = new List<string>();
            foreach (var file in files)
            {
                var commonDefendantFile = _mediator.GetCommonDefendantFile(file.Id.ToString());
                DeleteFile(file.Url, id);
                var fileName = file.FileName;
                var commonDefendant = _mediator.GetCommonDefendant(file.EntityId);
                var alert = _saveService.Delete<CommonDefendantFile>(file.Id);
                if (alert.IsSuccess())
                {
                    commonDefendant.CommonDefendantFiles.Remove(commonDefendantFile);
                    _saveService.Save(commonDefendant);
                    successFileNames.Add(fileName);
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

        private void DeleteFile(string fileName, string id)
        {
            using (new AppPoolUserImpersonator())
            {
                var filePath = _mediator.Send(new GetStorageDirectory.Request(Core.Constants.FilePaths.UploadCommonDefendantDocumentsDirectory, _mediator.Send(new GetDirectoryStructureForFile.Request(id)).Result)).Result;
                filePath = Path.Combine(filePath, id, fileName);

                _mediator.Send(new DeleteFile.Request(filePath)).Wait();
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var fileLookup = _mediator.Send(new ListCommonDefendantFilesAngular.Request(request.Id)).Result.Files.ToDictionary(x=>x.Id);

            var files = new List<EntityFileModel>();
            foreach (var fileInfo in request.Files)
            {
                if (!fileLookup.TryGetValue(fileInfo.Id, out var file))
                {
                    return Alert.GetIdInvalidForTypeAlert<CommonDefendantFile>(fileInfo.Id.ToString());
                }
                files.Add(file);
            }

            return Delete(request.Id, files);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("File")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithId> Files { get; set; } = new List<SelectedValueWithId>();
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string Id { get; set; } = "";
        }
    }
}