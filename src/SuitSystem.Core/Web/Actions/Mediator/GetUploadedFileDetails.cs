using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Uploads;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetUploadedFileDetails : RequestHandler<GetUploadedFileDetails.Request, IList<FileDetail>>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUploadedFileDetails(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private IList<FileDetail> Get(FileUploadCaseType fileUploadCaseType, DateTime date, string id, int caseId)
        {
            var uploadedFiles = new List<string>();
            using (new AppPoolUserImpersonator())
            {
                var directoryStructure = _mediator.Send(new GetDirectoryStructureForFile.Request(id, date)).Result;
                var filePath = _mediator.Send(new GetStorageDirectory.Request(fileUploadCaseType.BaseDirectoryKey, directoryStructure)).Result;
                if (_fileSystemService.DirectoryExists(filePath))
                {
                    uploadedFiles = _mediator.Send(new GetFileList.Request(filePath, $"{id}*")).Result.ToList();
                }
            }

            var result = uploadedFiles
                .Select(x => _mediator.Send(new GetFileDetails.Request(x, fileUploadCaseType, caseId)).Result)
                .OrderByDescending(x => x.createDateTime)
                .ToList();
            return result;
        }

        protected override IList<FileDetail> Handle(Request request)
        {
            return Get(request.CaseType, request.Date, request.Id, request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<FileDetail>>
        {
            public Request(FileUploadCaseType caseType, DateTime date, string id, int caseId)
            {
                CaseType = caseType;
                Date = date;
                Id = id;
                CaseId = caseId;
            }

            public FileUploadCaseType CaseType { get; }
            public DateTime Date { get; }
            public string Id { get; }
            public int CaseId { get; }
        }
    }
}