using System;
using System.IO;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class CreateFileInTempDir : RequestHandler<CreateFileInTempDir.Request, Tuple<StreamWriter, string>>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateFileInTempDir(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        protected override Tuple<StreamWriter, string> Handle(Request request)
        {
            var outputFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, request.FileName ?? _mediator.Send(new GetTempFileName.Request()).Result);
            _mediator.DeleteFile(outputFilePath);
            var streamWriter = _fileSystemService.CreateFile(outputFilePath, request.Encoding);
            return new Tuple<StreamWriter, string>(streamWriter, outputFilePath);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<StreamWriter, string>>
        {
            public Request(string fileName = null, Encoding encoding = null)
            {
                FileName = fileName;
                Encoding = encoding;
            }

            public string FileName { get; }
            public Encoding Encoding { get; }
        }
    }
}