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
    public sealed class GetEntityFile : RequestHandler<GetEntityFile.Request, string>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEntityFile(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private string GetPath(string entityId, string id, string uploadDirectory, string fileName)
        {
            var result = _mediator.Send(new GetDirectoryStructureForFile.Request(entityId)).Result;
            var uploadedFiles = new List<string>();
            using (new AppPoolUserImpersonator())
            {
                var filePath = _mediator.Send(new GetStorageDirectory.Request(uploadDirectory, result)).Result;
                filePath = Path.Combine(filePath, entityId);
                if (_fileSystemService.DirectoryExists(filePath))
                {
                    var formattedFileName = fileName.Replace(".", "*");
                    uploadedFiles = _mediator.Send(new GetFileList.Request(filePath, $"{id}.{formattedFileName}*")).Result.ToList();
                }
            }

            var path = uploadedFiles.FirstOrDefault();
            return !string.IsNullOrEmpty(path) ? Path.GetFileName(path) : "";
        }

        protected override string Handle(Request request)
        {
            return GetPath(request.EntityId, request.Id, request.UploadDirectory, request.FileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string entityId, string id, string uploadDirectory, string fileName)
            {
                Id = id;
                UploadDirectory = uploadDirectory;
                EntityId = entityId;
                FileName = fileName;
            }

            public string Id { get; }
            public string UploadDirectory { get; }
            public string EntityId { get; }
            public string FileName { get; }
        }
    }
}