using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetFormBankFile : RequestHandler<GetFormBankFile.Request, string>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFormBankFile(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private string GetPath(string id, string fileName)
        {
            var uploadedFiles = new List<string>();
            using (new AppPoolUserImpersonator())
            {
                var uploadFormBankDocumentsDirectory = Core.Constants.FilePaths.UploadFormsBankDirectory;
                var directoryStructureForFile = _mediator.Send(new GetDirectoryStructureForFile.Request(id)).Result;
                var filePath = _mediator.Send(new GetStorageDirectory.Request(uploadFormBankDocumentsDirectory, directoryStructureForFile)).Result;
                filePath = Path.Combine(filePath, id);
                if (_fileSystemService.DirectoryExists(filePath))
                {
                    var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                    var originalFileWithoutDots = fileNameWithoutExtension?.Replace(".", " ") ?? "";

                    uploadedFiles = _mediator.Send(new GetFileList.Request(filePath, $"{id}.{originalFileWithoutDots}*")).Result.ToList();
                }
            }

            var path = uploadedFiles.FirstOrDefault();
            return !string.IsNullOrEmpty(path) ? Path.GetFileName(path) : "";
        }

        protected override string Handle(Request request)
        {
            return GetPath(request.Id, request.FileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string id, string fileName)
            {
                Id = id;
                FileName = fileName;
            }

            public string Id { get; }
            public string FileName { get; }
        }
    }
}