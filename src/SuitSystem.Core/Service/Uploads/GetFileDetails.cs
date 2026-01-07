using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Uploads
{
    [UsedImplicitly]
    public sealed class GetFileDetails : RequestHandler<GetFileDetails.Request, FileDetail>
    {
        public static readonly string Stamped = "stamped";
        private readonly IMediator _mediator;
        private readonly IFileSystemService _fileSystemService;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFileDetails(
            IRepository repository,
            IMediator mediator,
            IFileSystemService fileSystemService)
        {
            _repository = repository;
            _mediator = mediator;
            _fileSystemService = fileSystemService;
        }

        private FileDetail Get(string fileNameWithDetails, FileUploadCaseType fileUploadCaseType, int caseId)
        {
            var fileNameHasDirectory = fileNameWithDetails.Contains(":") || fileNameWithDetails.Contains(@"\");
            var physicalDir = fileNameHasDirectory ? Path.GetDirectoryName(fileNameWithDetails) : "";
            var physicalFileName = fileNameHasDirectory ? Path.GetFileName(fileNameWithDetails) : fileNameWithDetails;
            physicalFileName = _mediator.Send(new RemoveInvalidCharactersFromFilePath.Request(physicalFileName)).Result;

            // ReSharper disable once AssignNullToNotNullAttribute
            var fullPath = Path.Combine(physicalDir, physicalFileName);
            string fileName;
            var fileLastWriteTime = DateTime.Today; // can't be blank
            if (fileNameHasDirectory)
            {
                var fileInfo = new FileInfo(fullPath);
                fileName = fileInfo.Name;
                fileLastWriteTime = fileInfo.LastWriteTime;
            }
            else
            {
                fileName = fileNameWithDetails;
            }

            var fileParts = new StoredFileNameParts(fileName);
            if (fileNameHasDirectory && !fileParts.HasHash)
            {
                using (new AppPoolUserImpersonator())
                {
                    using (var stream = _fileSystemService.OpenRead(fullPath))
                    {
                        var fileBytes = new byte[stream.Length];
                        // ReSharper disable once MustUseReturnValue
                        stream.Read(fileBytes, 0, fileBytes.Length);
                        var hash = fileBytes.GetHashForUseInFileName();
                        // add the hash
                        fileParts.FileHash = hash;
                    }

                    fileName = physicalFileName = fileParts.ToString();
                    var newPath = Path.Combine(physicalDir, physicalFileName);
                    _fileSystemService.MoveFile(fullPath, newPath);
                }
            }
            var baseFileName = fileParts.BaseFileName;
            var fileUploadType = _repository.TryGet(new GetLegalDocumentByBaseFileNameQuery(baseFileName)) ?? _repository.Get(new GetLegalDocumentByBaseFileNameQuery("other"));

            var fileCreateDetails = fileUploadCaseType.GetFileCreateDetails(_repository, fileName, caseId);
            var fileDetail = new FileDetail
            {
                name = $"{fileParts.FileDescription}{fileParts.FileExtension}",
                nameWithoutExtension = fileParts.FileDescription,
                extension = fileParts.FileExtension,
                url = fileName,
                path = fileNameWithDetails,
                fileType = fileUploadType.Name,
                createdBy = fileCreateDetails.CreatedBy,
                createDateTime = fileCreateDetails.CreateDateTime ?? fileLastWriteTime,
                stamped = fileParts.IsStamped,
                fileUploadFor = fileUploadCaseType.Key,
                fileHash = fileParts.FileHash
            };
            fileDetail.createDate = $"{fileDetail.createDateTime:g}";
            return fileDetail;
        }
        
        protected override FileDetail Handle(Request request)
        {
            return Get(request.FileNameWithDetails, request.FileUploadCaseType, request.BankruptcyCaseOrSuitCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FileDetail>
        {
            public Request(string fileNameWithDetails, FileUploadCaseType fileUploadCaseType, int bankruptcyCaseOrSuitCaseId)
            {
                FileNameWithDetails = fileNameWithDetails;
                FileUploadCaseType = fileUploadCaseType;
                BankruptcyCaseOrSuitCaseId = bankruptcyCaseOrSuitCaseId;
            }

            public string FileNameWithDetails { get; }
            public FileUploadCaseType FileUploadCaseType { get; }
            public int BankruptcyCaseOrSuitCaseId { get; }
        }
    }
}