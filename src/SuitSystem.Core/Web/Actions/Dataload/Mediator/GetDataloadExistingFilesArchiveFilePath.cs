using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class GetDataloadExistingFilesArchiveFilePath : RequestHandler<GetDataloadExistingFilesArchiveFilePath.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadExistingFilesArchiveFilePath(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string GetDirectory()
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            return Path.Combine(dataloadDirectory, "existing");
        }

        protected override string Handle(Request request)
        {
            return GetDirectory();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
        }
    }
}