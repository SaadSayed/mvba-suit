using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Common.Messaging
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCodeCachePath : RequestHandler<GetEFileTexasCodeCachePath.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCodeCachePath(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get(string requestTempDir)
        {
            return nameof(GetEFileTexasCodeCachePath).TryGetFromSessionStorage(() =>
            {
                var tempDir = requestTempDir ?? _mediator.Send(new GetTempPath.Request()).Result;

                var cacheDir = Path.Combine(tempDir, "eFileTexasCodeCache");

                _mediator.Send(new CreateDirectory.Request(cacheDir)).Wait();

                return cacheDir;
            });
        }

        protected override string Handle(Request request)
        {
            return Get(request.TempDir);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string tempDir = null)
            {
                TempDir = tempDir;
            }

            public string TempDir { get; }
        }
    }
}