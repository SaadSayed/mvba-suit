using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class GetNetDataDataloadFiles : RequestHandler<GetNetDataDataloadFiles.Request, List<FileAndType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNetDataDataloadFiles(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<FileAndType> GetFiles(string fileName)
        {
            var files = new List<FileAndType>();

            var dataloadDirFiles = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType.ClientSoftwareType == ClientSoftwareType.NetData)
                .ToList();
            var parentFileInfo = dataloadDirFiles.FirstOrDefault(x => Path.GetFileName(x.FileName) == Path.GetFileName(fileName));
            if (!(parentFileInfo is null))
            {
                files.Add(parentFileInfo);
            }

            // look for any files other than the primary (like secondary) that might need to be archived with it
            var expectedFileExtension = Path.GetExtension(fileName);
            var potentialTaxRecordFiles = dataloadDirFiles
                .Where(x => x.FileType == FileType.NetDataTaxRecords)
                .Where(x => Path.GetExtension(x.FileName) == expectedFileExtension)
                .Where(x => Path.GetFileName(x.FileName).Substring(0, 4) == Path.GetFileName(fileName).Substring(0, 4))
                .ToList();
            files.AddRange(potentialTaxRecordFiles);
            return files;
        }

        protected override List<FileAndType> Handle(Request request)
        {
            return GetFiles(request.FileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<FileAndType>>
        {
            public Request(string fileName)
            {
                FileName = fileName;
            }

            public string FileName { get; }
        }
    }
}