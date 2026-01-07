using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class GetPAndADataloadFiles : RequestHandler<GetPAndADataloadFiles.Request, List<FileAndType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPAndADataloadFiles(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<FileAndType> GetFiles(string fileName)
        {
            var files = new List<FileAndType>();

            var dataloadDirFiles = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType.ClientSoftwareType == ClientSoftwareType.PAndA)
                .ToList();
            var parentFileInfo = dataloadDirFiles.FirstOrDefault(x => Path.GetFileName(x.FileName) == Path.GetFileName(fileName));
            if (!(parentFileInfo is null))
            {
                files.Add(parentFileInfo);
            }

            // look for any files other than the primary (like secondary) that might need to be archived with it
            var suffix = fileName.Substring(fileName.LastIndexOf("Ownership", StringComparison.CurrentCulture) + "Ownership".Length);
            var potentialTaxRecordFiles = dataloadDirFiles
                .Where(x => x.FileType == FileType.PAndATaxRecords)
                .Where(x => x.FileName.Contains(suffix))
                .ToList();
            files.AddRange(potentialTaxRecordFiles);
            var potentialCodeLookupFiles = dataloadDirFiles
                .Where(x => x.FileType == FileType.PAndAOwnershipCollectionCodes)
                .Where(x => x.FileName.Contains(suffix))
                .ToList();
            files.AddRange(potentialCodeLookupFiles);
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