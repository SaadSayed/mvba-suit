using System.Collections.Generic;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ReadLinesFromFile : RequestHandler<ReadLinesFromFile.Request, IEnumerable<string>>
    {
        private readonly IFileSystemService _fileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public ReadLinesFromFile(
            IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }

        protected override IEnumerable<string> Handle(Request request)
        {
            return _fileSystemService.ReadLines(request.FilePath, request.Encoding);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<string>>
        {
            public Request(string filePath, Encoding encoding = null)
            {
                FilePath = filePath;
                Encoding = encoding;
            }

            public string FilePath { get; }
            public Encoding Encoding { get; }
        }
    }
}