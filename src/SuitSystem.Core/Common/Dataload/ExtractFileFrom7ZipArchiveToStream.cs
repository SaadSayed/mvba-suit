using System;
using System.Diagnostics;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SevenZip;

using SuitSystem.Core.Infrastructure.Messaging;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class ExtractFileFrom7ZipArchiveToStream : RequestHandler<ExtractFileFrom7ZipArchiveToStream.Request>
    {
        private static void Extract(string archiveFile, string file, Stream stream)
        {
            SevenZipHelper.Initialize7Zip();
            using (stream)
            {
                using (var sevenZipExtractor = new SevenZipExtractor(archiveFile))
                {
                    if (!sevenZipExtractor.ArchiveFileNames.Contains(file))
                    {
                        throw new ArgumentException("Archive " + archiveFile + " does not contain file: " + file);
                    }

                    sevenZipExtractor.ExtractFile(file, stream);
                }
            }
        }

        protected override void Handle(Request request)
        {
            Extract(request.ArchiveFile, request.File, request.Stream);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            /// <summary>
            ///     extracts a file from the archive to a temp file into the given stream
            /// </summary>
            /// <param name="archiveFile"></param>
            /// <param name="file"></param>
            /// <param name="stream"></param>
            public Request(string archiveFile, string file, Stream stream)
            {
                ArchiveFile = archiveFile;
                File = file;
                Stream = stream;
            }

            public string ArchiveFile { get; }
            public string File { get; }
            public Stream Stream { get; }
        }
    }
}