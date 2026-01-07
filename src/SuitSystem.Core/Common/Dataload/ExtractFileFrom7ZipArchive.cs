using System;
using System.Diagnostics;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SevenZip;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Infrastructure.Messaging;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class ExtractFileFrom7ZipArchive : RequestHandler<ExtractFileFrom7ZipArchive.Request, string>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ExtractFileFrom7ZipArchive(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Extract(string archiveFile, string file)
        {
            SevenZipHelper.Initialize7Zip();
            var tempFile = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, file);
            using (var tempFileStream = File.OpenWrite(tempFile))
            {
                using (var sevenZipExtractor = new SevenZipExtractor(archiveFile))
                {
                    var readOnlyCollection = sevenZipExtractor.ArchiveFileNames;
                    if (!readOnlyCollection.Contains(file))
                    {
                        throw new ArgumentException("Archive " + archiveFile + " does not contain file: " + file);
                    }

                    sevenZipExtractor.ExtractFile(file, tempFileStream);
                }
            }

            return tempFile;
        }

        protected override string Handle(Request request)
        {
            return Extract(request.ArchiveFile, request.File);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            /// <summary>
            ///     extracts a file from the archive to a temp file and returns the path to that temp file
            /// </summary>
            /// <param name="archiveFile"></param>
            /// <param name="file"></param>
            public Request(string archiveFile, string file)
            {
                ArchiveFile = archiveFile;
                File = file;
            }

            public string ArchiveFile { get; }
            public string File { get; }
        }
    }
}