using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Uploads;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class SaveStampedFile : RequestHandler<SaveStampedFile.Request, string>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStampedFile(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private string Save(byte[] byteArray, string code, string originalFileNameWithoutExtension, Case @case, string fileExtension = ".pdf")
        {
            var fileUploadFor = FileUploadCaseType.SuitCase;
            var fileNameDetails = new FileNameDetails(@case.DateCreated, @case.ControlNumber);
            var uploadedFiles = GetUploadedFiles(fileUploadFor, fileNameDetails.CreateDate, fileNameDetails.Id).ToArray();

            var hash = byteArray.GetHashForUseInFileName();
            var fileName = CreateStampedFileName(fileNameDetails, code, originalFileNameWithoutExtension, hash, fileExtension);
            var matches = uploadedFiles.Where(x => x.Contains(fileName)).ToArray();
            if (matches.Any())
            {
                return matches.First();
            }

            var partialFileName = $".{originalFileNameWithoutExtension}.";
            matches = uploadedFiles.Where(x => x.Contains(partialFileName)).ToArray();
            foreach (var match in matches)
            {
                var itsBytes = File.ReadAllBytes(match);
                var itsHash = itsBytes.GetHashForUseInFileName();
                if (itsHash == hash)
                {
                    return match;
                }
            }

            var directoryStructureForFile = _mediator.Send(new GetDirectoryStructureForFile.Request(fileNameDetails.Id, fileNameDetails.CreateDate)).Result;
            var path = SaveFile(byteArray, fileUploadFor, directoryStructureForFile, fileName);
            return path;
        }

        private string SaveFile(byte[] file, FileUploadCaseType fileUploadCaseType, string directoryStructureForFile, string fileName)
        {
            using (new AppPoolUserImpersonator())
            {
                var directoryInfo = _fileSystemService.CreateDirectory(_mediator.Send(new GetStorageDirectory.Request(fileUploadCaseType.BaseDirectoryKey, directoryStructureForFile)).Result);
                var path = Path.Combine(directoryInfo.FullName, fileName);
                if (!_mediator.FileExists(path))
                {
                    File.WriteAllBytes(path, file);
                }

                return path;
            }
        }

        private static string CreateStampedFileName(FileNameDetails fileNameDetails, string code, string originalFileNameWithoutExtension, string hash, string fileExtension)
        {
            var storedFileName = new StoredFileNameParts
            {
                CaseId = fileNameDetails.Id,
                BaseFileName = code,
                FileDescription = originalFileNameWithoutExtension,
                FileHash = hash,
                IsStamped = true,
                FileExtension = fileExtension ?? ".pdf"
            };

            return storedFileName.ToString();
        }

        private IEnumerable<string> GetUploadedFiles(FileUploadCaseType fileUploadCaseType, DateTime date, string id)
        {
            var uploadedFiles = new List<string>();
            using (new AppPoolUserImpersonator())
            {
                var filePath = _mediator.Send(new GetStorageDirectory.Request(fileUploadCaseType.BaseDirectoryKey, _mediator.Send(new GetDirectoryStructureForFile.Request(id, date)).Result)).Result;
                if (_fileSystemService.DirectoryExists(filePath))
                {
                    uploadedFiles = _mediator.Send(new GetFileList.Request(filePath, $"{id}*")).Result.ToList();
                }
            }

            return uploadedFiles;
        }

        protected override string Handle(Request request)
        {
            return Save(request.Bytes, request.Code, request.OriginalFileNameWithoutExtension, request.Case, request.FileExtension);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(byte[] bytes, string code, string originalFileNameWithoutExtension, Case @case, string fileExtension)
            {
                Bytes = bytes;
                Code = code;
                OriginalFileNameWithoutExtension = originalFileNameWithoutExtension;
                Case = @case;
                FileExtension = fileExtension;
            }

            public byte[] Bytes { get; }
            public string Code { get; }
            public string OriginalFileNameWithoutExtension { get; }
            public Case Case { get; }
            public string FileExtension { get; }
        }
    }
}