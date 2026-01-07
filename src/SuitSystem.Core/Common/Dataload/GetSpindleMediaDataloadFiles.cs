using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetSpindleMediaDataloadFiles : RequestHandler<GetSpindleMediaDataloadFiles.Request, List<FileAndType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSpindleMediaDataloadFiles(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<FileAndType> GetFiles(string fileName)
        {
            var files = new List<FileAndType>();

            var dataloadDirFiles = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType.ClientSoftwareType == ClientSoftwareType.SpindleMedia)
                .ToList();
            var parentFileInfo = dataloadDirFiles.FirstOrDefault(x => Path.GetFileName(x.FileName) == Path.GetFileName(fileName));
            if (!(parentFileInfo is null))
            {
                files.Add(parentFileInfo);
            }

            // look for any files other than the primary (like secondary) that might need to be archived with it
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            // ReSharper disable once PossibleNullReferenceException
            var expectedFileExtension = new string(fileNameWithoutExtension.SkipWhile(char.IsLetter).TakeWhile(char.IsDigit).ToArray()); // 6 digit date or 2 digit month
            var potentialTaxRecordFiles = dataloadDirFiles
                .Where(x => x.FileType == FileType.SpindleMediaTaxRecords)
                .Where(x => x.FileName.Contains(expectedFileExtension))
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