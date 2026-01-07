using System.IO;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class CreateFile : RequestHandler<CreateFile.Request, StreamWriter>
    {
        private readonly IFileSystemService _fileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateFile(
            IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }

        protected override StreamWriter Handle(Request request)
        {
            return _fileSystemService.CreateFile(request.FilePath, request.Encoding);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StreamWriter>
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