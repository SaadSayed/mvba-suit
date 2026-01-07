using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class CreateMapoutFromSouthwestData : RequestHandler<CreateMapoutFromSouthwestData.Request, DataloadPreVerifyModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateMapoutFromSouthwestData(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private DataloadPreVerifyModel Create(string fileName, string dataloadFileDateStr, string jurisdictionKey, bool archiveFilesWhenDone, string maxTaxYearWanted, int mapYear9999To)
        {
            var result = new DataloadPreVerifyModel();
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var dataFileInDataloadDirectory = Path.Combine(dataloadDirectory, fileName);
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

            var convertedClientFileInfo = _mediator.Send(new ConvertSouthwestDataToMapoutFile.Request(jurisdictionKey, dataloadFileDateStr, dataFileInDataloadDirectory, maxTaxYearWanted, mapYear9999To)).Result;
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

                var files = _mediator.Send(new GetSouthwestDataDataloadFiles.Request(fileName)).Result;
                _ravenDbMessageRepository.Save(new ArchiveDataloadFilesAsync.Request(files.Select(x => x.FileName).ToList(), archiveFilesWhenDone, jurisdictionKey), _mediator.CurrentUser().LoginName);
            }

            return result;
        }

        protected override DataloadPreVerifyModel Handle(Request request)
        {
            return Create(request.FileName, request.DataloadFileDate, request.JurisdictionKey, request.ArchiveFiles, request.MaxTaxYearWanted, request.MapYear9999To);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPreVerifyModel>
        {
            public Request(string fileName, string dataloadFileDate, string jurisdictionKey, bool archiveFiles, string maxTaxYearWanted, int mapYear9999To)
            {
                FileName = fileName;
                DataloadFileDate = dataloadFileDate;
                JurisdictionKey = jurisdictionKey;
                ArchiveFiles = archiveFiles;
                MaxTaxYearWanted = maxTaxYearWanted;
                MapYear9999To = mapYear9999To;
            }

            public string FileName { get; }
            public string DataloadFileDate { get; }
            public string JurisdictionKey { get; }
            public bool ArchiveFiles { get; }
            public string MaxTaxYearWanted { get; }
            public int MapYear9999To { get; }
        }
    }
}