using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Common.Messaging
{
    [UsedImplicitly]
    public sealed class GetTempPath : RequestHandler<GetTempPath.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTempPath(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get()
        {
            var applicationDirectory = Utilities.PathUtility.SuitSystemWeb;

            var parentDir = Path.GetDirectoryName(applicationDirectory);
            // ReSharper disable once AssignNullToNotNullAttribute
            var tempDir = Path.Combine(parentDir, "temp");

            _mediator.Send(new CreateDirectory.Request(tempDir)).Wait();

            return tempDir;
        }

        protected override string Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
        }
    }
}