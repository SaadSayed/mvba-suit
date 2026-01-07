using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetStorageDirectory : RequestHandler<GetStorageDirectory.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStorageDirectory(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string GetBaseDirectory(string fileUploadBaseDirectoryKey)
        {
            var baseDirectory = _mediator.GetApplicationConfigurationSetting(fileUploadBaseDirectoryKey);
            return baseDirectory;
        }

        private string Get(string baseDirectoryKey, string path)
        {
            var baseDirectory = GetBaseDirectory(baseDirectoryKey);
            return Path.Combine(baseDirectory, path);
        }

        protected override string Handle(Request request)
        {
            return Get(request.BaseDirectoryKey, request.Path);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string baseDirectoryKey, string path)
            {
                BaseDirectoryKey = baseDirectoryKey;
                Path = path;
            }

            public string BaseDirectoryKey { get; }
            public string Path { get; }
        }
    }
}