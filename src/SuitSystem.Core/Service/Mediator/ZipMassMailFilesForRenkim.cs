using System;
using System.IO;
using System.IO.Compression;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class ZipMassMailFilesForRenkim : RequestHandler<ZipMassMailFilesForRenkim.Request, Notification>
    {

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ZipMassMailFilesForRenkim(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Notification Handle(Request request)
        {
            // ReSharper disable once PossibleInvalidOperationException
            var massMailDirectory = Path.GetDirectoryName(request.OutputDirectory);
            // ReSharper disable AssignNullToNotNullAttribute
            // ReSharper disable once PossibleInvalidOperationException
            var letterDateValue = request.LetterDate;
            var businessInkDir = Path.Combine(massMailDirectory, "BusinessInk");
            _mediator.Send(new CreateDirectory.Request(businessInkDir)).Wait();

            var letterTemplateName = GetValidFileName.CleanFileName(request.LetterTemplate);
            var zipOrderingPart = "";
            var count = 1;
            var outputFileName = Path.Combine(businessInkDir, "MVBA_PROP_" + request.JurisdictionCode + "_" + letterDateValue.ToString("yyyyMMdd") + "_" + letterTemplateName.ToUpper() + ".Renkim.zip");
            while (_mediator.FileExists(outputFileName))
            {
                // the goal is to not overwrite older zip files by adding a suffix such that the new file ends up alphabetically last.
                zipOrderingPart = count++.ToString("D4");
                outputFileName = Path.Combine(businessInkDir, "MVBA_PROP_" + request.JurisdictionCode + "_" + letterDateValue.ToString("yyyyMMdd") + "_" + letterTemplateName.ToUpper() + ".Renkim." + zipOrderingPart + ".zip");
            }
            CreateZipFile(request.FileNameDateTime, request.OutputDirectory, request.JurisdictionCode, x => !x.Contains("Letters"), outputFileName);
            outputFileName = Path.Combine(request.OutputDirectory, request.JurisdictionCode + " " + letterDateValue.ToString("yyyy MM dd") + " " + letterTemplateName + ".Renkim" + (zipOrderingPart.Length > 0 ? "." + zipOrderingPart : "") + ".zip");
            _mediator.Send(new CreateDirectory.Request(request.OutputDirectory)).Wait();
            CreateZipFile(request.FileNameDateTime, request.OutputDirectory, request.JurisdictionCode, x => true, outputFileName, true);
            return Notification.Empty;
        }

        private void CreateZipFile(DateTime fileNameDateTime, string directory, string jurisdictionCode, Func<string, bool> fileFilter, string zipCreatePath, bool removeArchivedFiles = false)
        {
            var fileNamePrefix = "MassMail_" + jurisdictionCode + "_" + fileNameDateTime.DisplayAs_19760923_UNDERSCORE_211532() + "__";
            var allFiles = _mediator.Send(new GetFileList.Request(directory, fileNamePrefix + "*.*")).Result;
            var files = allFiles.Where(x => !x.Contains(".zip")).Where(x=>!x.Contains("CSG")).Where(fileFilter).ToList();

            if (_mediator.FileExists(zipCreatePath))
            {
                _mediator.DeleteFile(zipCreatePath);
            }
            using (var archive = ZipFile.Open(zipCreatePath, ZipArchiveMode.Create))
            {
                foreach (var filePath in files)
                {
                    archive.CreateEntryFromFile(filePath, Path.GetFileName(filePath).Replace(".Renkim",""), CompressionLevel.Optimal);
                }
            }

            if (removeArchivedFiles)
            {
                foreach (var file in files)
                {
                    _mediator.DeleteFile(file);
                }
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(DateTime fileNameDateTime, DateTime letterDate, string letterTemplate, string jurisdictionCode, string outputDirectory)
            {
                LetterDate = letterDate;
                FileNameDateTime = fileNameDateTime;
                LetterTemplate = letterTemplate;
                JurisdictionCode = jurisdictionCode;
                OutputDirectory = outputDirectory;
            }

            public DateTime LetterDate { get; }
            public DateTime FileNameDateTime { get; }
            public string LetterTemplate { get; }
            public string JurisdictionCode { get; }
            public string OutputDirectory { get; }
        }

    }
}