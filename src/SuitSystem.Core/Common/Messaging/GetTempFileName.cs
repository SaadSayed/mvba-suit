using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Common.Messaging
{
    [UsedImplicitly]
    public sealed class GetTempFileName : RequestHandler<GetTempFileName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTempFileName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get()
        {
            var tempPath = _mediator.Send(new GetTempPath.Request()).Result;
            var guid = Guid.NewGuid();
            var tempFileName = Path.Combine(tempPath, guid + ".tmp");
            return tempFileName;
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