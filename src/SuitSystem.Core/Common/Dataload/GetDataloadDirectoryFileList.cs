using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadDirectoryFileList : RequestHandler<GetDataloadDirectoryFileList.Request, IList<FileAndType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadDirectoryFileList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<FileAndType> GetFileList()
        {
            var fileTypes = FileType.GetAll().OrderBy(x => x.TestOrder).ToList();
            var directory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var files = _mediator.Send(new GetFileList.Request(directory)).Result
                .Select(fileName => { return new FileAndType { FileName = fileName, FileType = fileTypes.First(x => x.IsMatch(fileName)) }; })
                .ToList();
            return files;
        }

        protected override IList<FileAndType> Handle(Request request)
        {
            return GetFileList();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<FileAndType>>
        {
        }
    }
}