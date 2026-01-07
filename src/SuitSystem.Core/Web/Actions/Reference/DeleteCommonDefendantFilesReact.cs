using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteCommonDefendantFilesReact : RequestHandler<DeleteCommonDefendantFilesReact.Request, Alert>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCommonDefendantFilesReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(List<CommonDefendantFile> commonDefendantFiles)
        {
            var successFileNames = new List<string>();
            var errorFileNames = new List<string>();
            foreach (var commonDefendantFile in commonDefendantFiles)
            {
                DeleteFile(commonDefendantFile.FileName, commonDefendantFile.Id.ToString());
                var fileName = commonDefendantFile.FileName;
                var commonDefendant = commonDefendantFile.CommonDefendant;
                var alert = _saveService.Delete<CommonDefendantFile>(commonDefendantFile.Id);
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


            var files = request.FileIds.Select(x=> _mediator.GetCommonDefendantFile(x)).ToList(); // checked

            return Delete(files);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("File"), ValidationType(typeof(CommonDefendantFile))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> FileIds { get; set; } = new List<string>();
        }
    }
}