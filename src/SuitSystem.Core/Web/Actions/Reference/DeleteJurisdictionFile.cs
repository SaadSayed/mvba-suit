using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteJurisdictionFile : RequestHandler<DeleteJurisdictionFile.Request, Alert>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";

        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteJurisdictionFile(
            IRavenDbSaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(Request request)
        {
            var successFileNames = new List<string>();
            var errorFileNames = new List<string>();
            foreach (var file in request.Files)
            {
                if (file.Url.Contains("."))
                {
                    DeleteFile(file.Url, request.Key);
                    var fileName = file.FileName;
                    try
                    {
                        _saveService.Delete<RavenJurisdictionFile>(file.Key);
                        successFileNames.Add(fileName);
                    }
                    catch
                    {
                        errorFileNames.Add(fileName);
                    }
                }
                else
                {
                    errorFileNames.Add(file.FileName);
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
                var filePath = _mediator.Send(new GetStorageDirectory.Request(Core.Constants.FilePaths.UploadJurisdictionDocumentsDirectory, _mediator.Send(new GetDirectoryStructureForFile.Request(id)).Result)).Result;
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
            return Delete(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("File")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<EntityFileModel> Files { get; set; } = new List<EntityFileModel>();
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Key { get; set; } = "";
        }
    }
}