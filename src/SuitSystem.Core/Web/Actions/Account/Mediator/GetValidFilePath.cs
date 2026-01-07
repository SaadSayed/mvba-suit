using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetValidFilePath : RequestHandler<GetValidFilePath.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetValidFilePath(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get([NotNull] string fileName, string fileExtension)
        {
            return Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, _mediator.Send(new GetValidFileName.Request(_mediator.CurrentUser().LoginName + "_" + fileName, fileExtension)).Result);
        }

        protected override string Handle(Request request)
        {
            return Get(request.FileName, request.FileExtension);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string fileName, string fileExtension)
            {
                FileName = fileName;
                FileExtension = fileExtension;
            }

            public string FileName { get; }
            public string FileExtension { get; }
        }
    }
}