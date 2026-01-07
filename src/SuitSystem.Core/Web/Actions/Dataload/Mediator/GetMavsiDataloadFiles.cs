using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class GetMavsiDataloadFiles : RequestHandler<GetMavsiDataloadFiles.Request, List<FileAndType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMavsiDataloadFiles(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<FileAndType> GetFiles(string fileName, string secondaryFile)
        {
            var files = new List<FileAndType>();

            var dataloadDirFiles = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType.ClientSoftwareType == ClientSoftwareType.Mavsi)
                .ToList();
            var parentFileInfo = dataloadDirFiles.FirstOrDefault(x => Path.GetFileName(x.FileName) == Path.GetFileName(fileName));
            if (!(parentFileInfo is null))
            {
                files.Add(parentFileInfo);
            }

            // look for any files other than the primary (like secondary) that might need to be archived with it
            if (!(secondaryFile is null))
            {
                var potentialTaxRecordFiles = dataloadDirFiles
                    .Where(x => x.FileType == FileType.MavsiCurrent)
                    .Where(x => Path.GetFileName(x.FileName) == secondaryFile)
                    .ToList();
                files.AddRange(potentialTaxRecordFiles);
            }

            return files;
        }

        protected override List<FileAndType> Handle(Request request)
        {
            return GetFiles(request.FileName, request.SecondaryFile);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<FileAndType>>
        {
            public Request(string fileName, string secondaryFile)
            {
                FileName = fileName;
                SecondaryFile = secondaryFile;
            }

            public string FileName { get; }
            public string SecondaryFile { get; }
        }
    }
}