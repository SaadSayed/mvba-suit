using System.Diagnostics;
using System.IO;

using ICSharpCode.SharpZipLib.Core;

using JetBrains.Annotations;

using MediatR;

using ICSharpCode.SharpZipLib.Zip;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	[UsedImplicitly]
	public sealed class ExtractFileFromZipArchiveToStream : RequestHandler<ExtractFileFromZipArchiveToStream.Request>
	{

		private static void Extract(string archiveFile, string file, Stream stream)
		{
			using (stream)
			{
				var zipFile = new ZipFile(archiveFile);
				foreach (ZipEntry zipEntry in zipFile)
				{
					if (!zipEntry.IsFile)
					{
						// Ignore directories
						continue;           
					}
					var entryFileName = zipEntry.Name;
					if (entryFileName != file)
					{
						continue;
					}
					var buffer = new byte[4096];  
					var zipStream = zipFile.GetInputStream(zipEntry);
					StreamUtils.Copy(zipStream, stream, buffer);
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
            public string ArchiveFile { get; }
            public string File { get; }
            public Stream Stream { get; }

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
        }
    }
}