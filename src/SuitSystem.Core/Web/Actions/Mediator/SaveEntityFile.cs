using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class SaveEntityFile : RequestHandler<SaveEntityFile.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveEntityFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void SaveFile(IHttpPostedFileBaseWrapper file, string directoryPath, string entityId, string id, string hash, string originalFileWithoutDots, string fileExtension)
        {
            var fileName = $"{id}.{originalFileWithoutDots}.{hash}{fileExtension}";
            if (fileName.Length > StoredFileNameParts.MaxFileNameLength)
            {
                // try to keep the file name + directory path from exceeding Windows maximum of 255 chars
                var maxLength = fileName.Length - StoredFileNameParts.MaxFileNameLength;
                var shorterFileName = originalFileWithoutDots.Substring(0, Math.Max(1, maxLength));
                fileName = $"{id}.{shorterFileName}.{hash}{fileExtension}";
            }

            var directoryStructureForFile = _mediator.Send(new GetDirectoryStructureForFile.Request(entityId)).Result;

            using (new AppPoolUserImpersonator())
            {
                var storageDirectory = _mediator.Send(new GetStorageDirectory.Request(directoryPath, directoryStructureForFile)).Result;
                storageDirectory = Path.Combine(storageDirectory, entityId);
                var filePath = CreateDirectory(storageDirectory);
                var path = Path.Combine(filePath, fileName);
                file.SaveAs(path);
            }
        }

        private string CreateDirectory(string directory)
        {
            _mediator.Send(new CreateDirectory.Request(directory)).Wait();
            return directory;
        }

        protected override void Handle(Request request)
        {
            SaveFile(request.HttpPostedFileBaseWrapper, request.DirectoryPath, request.EntityId, request.Id, request.Hash, request.OriginalFileWithoutDots, request.FileExtension);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IHttpPostedFileBaseWrapper httpPostedFileBaseWrapper, string directoryPath, string entityId, string id, string hash, string originalFileWithoutDots, string fileExtension)
            {
                HttpPostedFileBaseWrapper = httpPostedFileBaseWrapper;
                DirectoryPath = directoryPath;
                EntityId = entityId;
                Id = id;
                Hash = hash;
                OriginalFileWithoutDots = originalFileWithoutDots;
                FileExtension = fileExtension;
            }

            public IHttpPostedFileBaseWrapper HttpPostedFileBaseWrapper { get; }
            public string DirectoryPath { get; }
            public string EntityId { get; }
            public string Id { get; }
            public string Hash { get; }
            public string OriginalFileWithoutDots { get; }
            public string FileExtension { get; }
        }
    }
}