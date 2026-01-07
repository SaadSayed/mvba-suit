using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class GetCapitalAppraisalDataloadFiles : RequestHandler<GetCapitalAppraisalDataloadFiles.Request, List<FileAndType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCapitalAppraisalDataloadFiles(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<FileAndType> GetFiles(string filePath)
        {
            var files = new List<FileAndType>();

            var dataloadDirFiles = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType.ClientSoftwareType == ClientSoftwareType.CapitalAppraisalGroup)
                .ToList();
            var parentFileInfo = dataloadDirFiles.FirstOrDefault(x => Path.GetFileName(x.FileName) == Path.GetFileName(filePath));
            if (!(parentFileInfo is null))
            {
                files.Add(parentFileInfo);
                filePath = parentFileInfo.FileName;
            }

            // look for any files other than the primary (like secondary) that might need to be archived with it
            var expectedAsOfDateTimestamp = new DataloadFileLine(FileType.GetFirstLine(filePath), 0, CapitalAppraisalGroupDataColumn.GetField).GetValue(CapitalAppraisalGroupDataColumn.FieldNames.AsOfTimestamp);
            var potentialTaxRecordFiles = dataloadDirFiles
                .Where(x => x.FileType == FileType.CapitalAppraisalGroupTaxRecords)
                .Where(x => new DataloadFileLine(FileType.GetFirstLine(x.FileName), 0, CapitalAppraisalGroupTaxRecordDataColumn.GetField).GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.AsOfTimestamp).StringValue == expectedAsOfDateTimestamp.StringValue)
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