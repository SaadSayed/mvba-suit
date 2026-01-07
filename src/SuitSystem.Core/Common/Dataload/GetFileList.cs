using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetFileList : RequestHandler<GetFileList.Request, IList<string>>
    {
        private readonly IFileSystemService _fileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFileList(
            IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }

        protected override IList<string> Handle(Request request)
        {
            return _fileSystemService.GetFiles(request.Path, request.SearchPattern);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<string>>
        {
            public Request(string path, string searchPattern = "*")
            {
                Path = path;
                SearchPattern = searchPattern;
            }

            public string Path { get; }
            public string SearchPattern { get; }
        }
    }
}