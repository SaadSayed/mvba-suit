using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class CreateMapoutFromSpindleMedia : RequestHandler<CreateMapoutFromSpindleMedia.Request, DataloadPreVerifyModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateMapoutFromSpindleMedia(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private DataloadPreVerifyModel Create(string accountInfoFile, string dataloadFileDateStr, string jurisdictionKey, bool archiveFilesWhenDone, string maxTaxYearWanted, string splitAccountsFileName)
        {
            var result = new DataloadPreVerifyModel();
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var splitAccountsFilePath = string.IsNullOrEmpty(splitAccountsFileName) ? null : Path.Combine(dataloadDirectory, splitAccountsFileName);
            var dataFileInDataloadDirectory = Path.Combine(dataloadDirectory, accountInfoFile);
            if (!_mediator.FileExists(dataFileInDataloadDirectory))
            {
                return new DataloadPreVerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + dataFileInDataloadDirectory + "'")
                };
            }
            if (!DateTime.TryParse(dataloadFileDateStr, out var parsedDate))
            {
                result.Alert = Alert.Failure("Please provide a valid File date.");
            }

            var currentDate = _mediator.CurrentDate();
            if (parsedDate.Year < Core.Constants.Years.MinDateYear || parsedDate.Year > currentDate.Year)
            {
                result.Alert = Alert.Failure("The File Date year must be between " + Core.Constants.Years.MinDateYear + " and " + currentDate.Year + ".");
            }

            var convertedClientFileInfo = _mediator.Send(new ConvertSpindleMediaToMapoutFile.Request(jurisdictionKey, dataloadFileDateStr, dataFileInDataloadDirectory, maxTaxYearWanted, splitAccountsFilePath)).Result;
            if (convertedClientFileInfo.Notification.HasErrors)
            {
                result.Alert = Alert.Failure(convertedClientFileInfo.Notification.Errors);
            }
            else
            {
                var tempPath = convertedClientFileInfo.MapoutFileName;
                var newFileName = "mapout" + jurisdictionKey + ".txt";
                var newFilePath = Path.Combine(dataloadDirectory, newFileName);
                _mediator.Send(new CopyFile.Request(tempPath, newFilePath, true, true)).Wait();
                result.DataloadFileName = newFileName;

                var files = _mediator.Send(new GetSpindleMediaDataloadFiles.Request(accountInfoFile)).Result;
                _ravenDbMessageRepository.Save(new ArchiveDataloadFilesAsync.Request(files.Select(x => x.FileName).ToList(), archiveFilesWhenDone, jurisdictionKey), _mediator.CurrentUser().LoginName);
            }

            return result;
        }

        protected override DataloadPreVerifyModel Handle(Request request)
        {
            return Create(request.FileName, request.DataloadFileDate, request.JurisdictionKey, request.ArchiveFiles, request.MaxTaxYearWanted, request.SplitAccountsFileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPreVerifyModel>
        {
            public Request(string fileName, string dataloadFileDate, string jurisdictionKey, bool archiveFiles, string maxTaxYearWanted, string splitAccountsFileName)
            {
                FileName = fileName;
                DataloadFileDate = dataloadFileDate;
                JurisdictionKey = jurisdictionKey;
                ArchiveFiles = archiveFiles;
                MaxTaxYearWanted = maxTaxYearWanted;
                SplitAccountsFileName = splitAccountsFileName;
            }

            public string FileName { get; }
            public string DataloadFileDate { get; }
            public string JurisdictionKey { get; }
            public bool ArchiveFiles { get; }
            public string MaxTaxYearWanted { get; }
            public string SplitAccountsFileName { get; }
        }
    }
}