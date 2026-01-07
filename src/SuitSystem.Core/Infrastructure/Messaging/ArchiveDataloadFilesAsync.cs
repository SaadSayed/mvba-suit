using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class ArchiveDataloadFilesAsync : RequestHandler<ArchiveDataloadFilesAsync.Request, Notification<ResultType>>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ArchiveDataloadFilesAsync(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private Notification<ResultType> Archive(List<string> files, bool moveFiles, string jurisdictionKey)
        {
            var archiveDir = _mediator.Send(new GetDataloadArchivePath.Request()).Result;
            _fileSystemService.CreateDirectory(archiveDir); // make sure it exists
            archiveDir = Path.Combine(archiveDir, jurisdictionKey);
            _fileSystemService.CreateDirectory(archiveDir); // make sure it exists

            var tempPath = _mediator.Send(new GetTempPath.Request()).Result;
            var currentTime = _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532();
            var zipCreatePath = Path.Combine(tempPath, $"client_{jurisdictionKey}_{currentTime}.7z");

            // create zip in local temp dir
            SevenZipFiles(files, zipCreatePath);

            // move zip to possibly network path
            _mediator.Send(new MoveFileToDirectory.Request(zipCreatePath, archiveDir, true)).Wait();

            if (moveFiles)
            {
                foreach (var file in files)
                {
                    _fileSystemService.DeleteFile(file);
                }
            }

            return new Notification<ResultType>
            {
                Item = ResultType.Processed
            };
        }

        private static void SevenZipFiles(List<string> files, string zipCreatePath)
        {
            var archive = SevenZipHelper.CreateCompressor();
            archive.CompressionMethod = SevenZip.CompressionMethod.Lzma2;
            archive.CompressFiles(zipCreatePath, files.ToArray());
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return Archive(request.Files, request.MoveFiles, request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(List<string> files, bool moveFiles, string jurisdictionKey = null)
            {
                Files = files;
                MoveFiles = moveFiles;
                JurisdictionKey = jurisdictionKey;
            }

            public List<string> Files { get; }
            public bool MoveFiles { get; }
            public string JurisdictionKey { get; }
            public MessagePriority Priority => MessagePriority.MediatRSlow;
        }
    }
}